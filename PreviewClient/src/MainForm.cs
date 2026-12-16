using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace TNTruckPreview
{
    public enum ScreenState
    {
        MainMenu,
        RoutePicker,
        Garage,
        MusicPlayer,
        Settings,
        Controls,
        Driving,
        Paused,
        MapOverlay
    }

    public class MainForm : Form
    {
        private readonly TruckSimEngine _sim = new TruckSimEngine();
        private readonly HashSet<Keys> _keys = new HashSet<Keys>();
        private readonly Stopwatch _clock = new Stopwatch();
        private double _lastTime;

        private IntPtr _hdc;
        private IntPtr _hglrc;
        private ScreenState _screen = ScreenState.MainMenu;
        private float _garageYaw = 35f;
        private bool _showTutorial = true;

        private Panel _menuHost;
        private Label _hudTopLeft;
        private Label _hudBottomRight;
        private Label _hudCenterPrompt;
        private Label _hudMusicBar;
        private Timer _frameTimer;

        private int _musicIdx = -1;
        private bool _musicPlaying = false;
        private bool _musicShuffle = false;
        private bool _musicRepeat = true;
        private readonly Random _rng = new Random();
        private readonly string _audioBaseDir;

        public MainForm() : this(AppDomain.CurrentDomain.BaseDirectory) { }

        public MainForm(string baseDir)
        {
            _audioBaseDir = Path.Combine(baseDir, "Audio");
            Text = "TN Truck Simulator - Roads of Tamil Nadu (3D Playable Build)";
            Width = 1280;
            Height = 760;
            StartPosition = FormStartPosition.CenterScreen;
            KeyPreview = true;
            SetStyle(ControlStyles.Opaque | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint, true);

            _sim.SpawnAtCity("chennai", "salem");
            _sim.OnPlaySfx = delegate(string sfx)
            {
                if (sfx == "collision") WinAudio.PlayOneShotWav(Path.Combine(_audioBaseDir, "SFX", "collision_thud.wav"));
            };

            string defaultSong = Path.Combine(_audioBaseDir, "Music", "tamil_highway_folk.wav");
            if (File.Exists(defaultSong) && !_sim.State.MusicPlaylist.Contains(defaultSong))
                _sim.State.MusicPlaylist.Add(defaultSong);

            BuildHudLabels();
            BuildMenuScreen();

            Load += OnFormLoad;
            FormClosing += OnFormClosing;
            KeyDown += OnKeyDownHandler;
            KeyUp += OnKeyUpHandler;
            MouseMove += OnMouseMoveHandler;

            _clock.Start();
            _lastTime = _clock.Elapsed.TotalSeconds;
            _frameTimer = new Timer { Interval = 16 };
            _frameTimer.Tick += OnTick;
            _frameTimer.Start();
        }

        private void OnFormLoad(object sender, EventArgs e)
        {
            _hdc = GL.GetDC(Handle);
            var pfd = new GL.PIXELFORMATDESCRIPTOR
            {
                nSize = 40,
                nVersion = 1,
                dwFlags = GL.PFD_DRAW_TO_WINDOW | GL.PFD_SUPPORT_OPENGL | GL.PFD_DOUBLEBUFFER,
                iPixelType = GL.PFD_TYPE_RGBA,
                cColorBits = 24,
                cDepthBits = 24,
                iLayerType = GL.PFD_MAIN_PLANE
            };
            int fmt = GL.ChoosePixelFormat(_hdc, ref pfd);
            GL.SetPixelFormat(_hdc, fmt, ref pfd);
            _hglrc = GL.wglCreateContext(_hdc);
            GL.wglMakeCurrent(_hdc, _hglrc);
        }

        private void OnFormClosing(object sender, FormClosingEventArgs e)
        {
            if (_frameTimer != null) _frameTimer.Stop();
            WinAudio.MciStop();
            SaveStorage.Save("autosave", _sim.State);
            if (_hglrc != IntPtr.Zero) GL.wglDeleteContext(_hglrc);
            if (_hdc != IntPtr.Zero) GL.ReleaseDC(Handle, _hdc);
        }

        private void BuildHudLabels()
        {
            _hudTopLeft = new Label
            {
                BackColor = Color.FromArgb(190, 18, 22, 28),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5f),
                Location = new Point(14, 14),
                Size = new Size(430, 108),
                Padding = new Padding(8),
                Visible = false
            };

            _hudBottomRight = new Label
            {
                BackColor = Color.FromArgb(195, 18, 22, 28),
                ForeColor = Color.FromArgb(245, 220, 110),
                Font = new Font("Consolas", 10f, FontStyle.Bold),
                Size = new Size(320, 142),
                Padding = new Padding(10),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                Location = new Point(ClientSize.Width - 335, ClientSize.Height - 156),
                Visible = false
            };

            _hudMusicBar = new Label
            {
                BackColor = Color.FromArgb(190, 18, 22, 28),
                ForeColor = Color.LightSkyBlue,
                Font = new Font("Segoe UI", 9f),
                Size = new Size(340, 56),
                Padding = new Padding(8),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
                Location = new Point(14, ClientSize.Height - 70),
                Visible = false
            };

            _hudCenterPrompt = new Label
            {
                BackColor = Color.FromArgb(215, 30, 60, 35),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(560, 38),
                Anchor = AnchorStyles.Bottom,
                Location = new Point((ClientSize.Width - 560) / 2, ClientSize.Height - 115),
                Visible = false
            };

            Controls.Add(_hudTopLeft);
            Controls.Add(_hudBottomRight);
            Controls.Add(_hudMusicBar);
            Controls.Add(_hudCenterPrompt);
        }

        private void ClearMenuHost()
        {
            if (_menuHost != null)
            {
                Controls.Remove(_menuHost);
                _menuHost.Dispose();
                _menuHost = null;
            }
        }

        private Panel CreateOverlayPanel(int w, int h, bool rightDocked)
        {
            ClearMenuHost();
            _menuHost = new Panel
            {
                BackColor = Color.FromArgb(228, 20, 24, 32),
                ForeColor = Color.White,
                Size = new Size(w, h),
                Location = rightDocked ? new Point(ClientSize.Width - w - 24, 24) : new Point((ClientSize.Width - w) / 2, (ClientSize.Height - h) / 2),
                AutoScroll = true,
                BorderStyle = BorderStyle.FixedSingle
            };
            Controls.Add(_menuHost);
            _menuHost.BringToFront();
            return _menuHost;
        }

        private Button MakeBtn(string text, int x, int y, int w, int h, Action onClick, Color bg)
        {
            var b = new Button
            {
                Text = text,
                UseMnemonic = false,
                Location = new Point(x, y),
                Size = new Size(w, h),
                FlatStyle = FlatStyle.Flat,
                BackColor = bg,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderColor = Color.FromArgb(90, 120, 155);
            b.Click += delegate { onClick(); };
            return b;
        }

        private Button MakeBtn(string text, int x, int y, int w, int h, Action onClick)
        {
            return MakeBtn(text, x, y, w, h, onClick, Color.FromArgb(44, 62, 86));
        }

        private void BuildMenuScreen()
        {
            _screen = ScreenState.MainMenu;
            SetHudVisibility(false);
            var p = CreateOverlayPanel(440, 560, false);

            var title = new Label
            {
                Text = "TN TRUCK SIMULATOR\nRoads of Tamil Nadu",
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 200, 65),
                Location = new Point(24, 18),
                Size = new Size(390, 64),
                TextAlign = ContentAlignment.MiddleCenter
            };
            p.Controls.Add(title);

            int y = 96;
            p.Controls.Add(MakeBtn("Continue Saved Game", 45, y, 350, 36, delegate
            {
                var loaded = SaveStorage.Load("slot_0") ?? SaveStorage.Load("autosave");
                if (loaded != null) { _sim.State = loaded; _sim.ShowToast("Loaded saved Tamil Nadu progress!"); }
                EnterDriving();
            }, Color.FromArgb(32, 112, 62)));
            y += 42;

            p.Controls.Add(MakeBtn("New Career / Cargo Missions", 45, y, 350, 36, delegate { BuildRoutePickerScreen("Career"); }));
            y += 42;

            p.Controls.Add(MakeBtn("Free Drive (Explore Tamil Nadu)", 45, y, 350, 36, delegate
            {
                _sim.GameMode = "FreeDrive";
                _sim.ActiveJob = null;
                _sim.SpawnAtCity(_sim.State.CurrentCityId, "salem");
                EnterDriving();
            }));
            y += 42;

            p.Controls.Add(MakeBtn("Parking Challenge (Chennai Hub)", 45, y, 350, 36, delegate
            {
                _sim.StartParkingChallenge();
                EnterDriving();
            }));
            y += 42;

            p.Controls.Add(MakeBtn("Time Challenge (Salem -> Coimbatore)", 45, y, 350, 36, delegate
            {
                _sim.StartJob(_sim.Jobs[1], "TimeChallenge");
                EnterDriving();
            }));
            y += 42;

            p.Controls.Add(MakeBtn("Truck Garage & 3D Customization", 45, y, 350, 36, BuildGarageScreen));
            y += 42;

            p.Controls.Add(MakeBtn("Offline Local Music Player", 45, y, 350, 36, BuildMusicScreen));
            y += 42;

            p.Controls.Add(MakeBtn("Settings (Graphics / Traffic / Weather)", 45, y, 350, 36, BuildSettingsScreen));
            y += 42;

            p.Controls.Add(MakeBtn("Controls & Help", 45, y, 350, 36, BuildControlsScreen));
            y += 42;

            p.Controls.Add(MakeBtn("Exit to Desktop", 45, y, 350, 36, Close, Color.FromArgb(130, 42, 42)));
        }

        private void BuildRoutePickerScreen(string mode)
        {
            _screen = ScreenState.RoutePicker;
            SetHudVisibility(false);
            var p = CreateOverlayPanel(680, 560, false);
            p.Controls.Add(new Label
            {
                Text = "Select Tamil Nadu Route & Cargo Job (All 13 Cities Connected)",
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = Color.Gold,
                Location = new Point(20, 14),
                Size = new Size(620, 30)
            });

            int y = 54;
            foreach (var jobItem in _sim.Jobs)
            {
                JobInfo job = jobItem;
                var fromC = _sim.CityMap[job.FromId];
                var toC = _sim.CityMap[job.ToId];
                string text = string.Format("{0} -> {1} | {2} ({3:0.0}T) | {4:0} km | Rs. {5:N0}",
                    fromC.Name, toC.Name, job.CargoName, job.WeightKg / 1000f, job.DistanceKm, job.RewardInr);
                var btn = MakeBtn(text, 20, y, 635, 38, delegate
                {
                    _sim.StartJob(job, mode);
                    EnterDriving();
                });
                btn.TextAlign = ContentAlignment.MiddleLeft;
                p.Controls.Add(btn);
                y += 44;
            }
            p.Controls.Add(MakeBtn("Back to Main Menu", 20, y + 8, 200, 36, BuildMenuScreen));
        }

        private void BuildGarageScreen()
        {
            _screen = ScreenState.Garage;
            SetHudVisibility(false);
            var p = CreateOverlayPanel(390, 620, true);

            p.Controls.Add(new Label
            {
                Text = string.Format("GARAGE & CUSTOMIZER\nBalance: Rs. {0:N0}\nDrag or use A/D to rotate 3D Truck", _sim.State.BalanceInr),
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Color.Gold,
                Location = new Point(16, 12),
                Size = new Size(350, 62)
            });

            int y = 80;
            p.Controls.Add(new Label { Text = "Select / Buy Indian Truck:", Location = new Point(16, y), Size = new Size(340, 20) });
            y += 22;
            foreach (var truckItem in _sim.Trucks)
            {
                TruckInfo t = truckItem;
                bool owned = _sim.State.OwnedTrucks.Contains(t.Id);
                string tag = _sim.State.ActiveTruckId == t.Id ? "[ACTIVE]" : (owned ? "[OWNED]" : string.Format("[Rs. {0:N0}]", t.PriceInr));
                p.Controls.Add(MakeBtn(string.Format("{0} ({1}x) {2}", t.Name, t.Axles, tag), 16, y, 350, 30, delegate
                {
                    if (owned) { _sim.State.ActiveTruckId = t.Id; _sim.State.FuelLiters = t.TankLiters; }
                    else if (_sim.State.BalanceInr >= t.PriceInr)
                    {
                        _sim.State.BalanceInr -= t.PriceInr;
                        _sim.State.OwnedTrucks.Add(t.Id);
                        _sim.State.ActiveTruckId = t.Id;
                        _sim.State.FuelLiters = t.TankLiters;
                    }
                    BuildGarageScreen();
                }));
                y += 34;
            }

            y += 6;
            p.Controls.Add(new Label { Text = "Cabin Paint (Visibly Changes 3D Model):", Location = new Point(16, y), Size = new Size(340, 20) });
            y += 22;
            string[] cNames = { "TN Red", "Peacock", "Turmeric", "Green" };
            float[] cR = { 0.86f, 0.10f, 0.92f, 0.12f };
            float[] cG = { 0.22f, 0.38f, 0.68f, 0.54f };
            float[] cB = { 0.12f, 0.78f, 0.10f, 0.24f };
            int cx = 16;
            for (int ci = 0; ci < cNames.Length; ci++)
            {
                int idx = ci;
                p.Controls.Add(MakeBtn(cNames[idx], cx, y, 84, 30, delegate
                {
                    _sim.State.Customization.CabR = cR[idx];
                    _sim.State.Customization.CabG = cG[idx];
                    _sim.State.Customization.CabB = cB[idx];
                }));
                cx += 88;
            }

            y += 38;
            p.Controls.Add(MakeBtn("Cycle Front Bumper", 16, y, 170, 32, delegate
            {
                _sim.State.Customization.BumperVariant = (_sim.State.Customization.BumperVariant + 1) % 3;
            }));
            p.Controls.Add(MakeBtn("Cycle Roof Lights", 194, y, 170, 32, delegate
            {
                _sim.State.Customization.RoofLightVariant = (_sim.State.Customization.RoofLightVariant + 1) % 3;
            }));

            y += 38;
            p.Controls.Add(MakeBtn("Cycle Wheel Rims", 16, y, 170, 32, delegate
            {
                _sim.State.Customization.RimVariant = (_sim.State.Customization.RimVariant + 1) % 3;
            }));
            p.Controls.Add(MakeBtn(string.Format("Engine Lv.{0} (Rs.25k)", _sim.State.Customization.EngineLevel), 194, y, 170, 32, delegate
            {
                if (_sim.State.Customization.EngineLevel < 2 && _sim.State.BalanceInr >= 25000)
                {
                    _sim.State.BalanceInr -= 25000;
                    _sim.State.Customization.EngineLevel++;
                    BuildGarageScreen();
                }
            }));

            y += 42;
            p.Controls.Add(MakeBtn("Save & Drive!", 16, y, 170, 36, delegate { SaveStorage.Save("slot_0", _sim.State); EnterDriving(); }, Color.FromArgb(32, 112, 62)));
            p.Controls.Add(MakeBtn("Back to Menu", 194, y, 170, 36, BuildMenuScreen));
        }

        private void BuildMusicScreen()
        {
            _screen = ScreenState.MusicPlayer;
            SetHudVisibility(false);
            var p = CreateOverlayPanel(520, 480, false);
            p.Controls.Add(new Label
            {
                Text = "OFFLINE LOCAL MUSIC PLAYER (MP3 / WAV)",
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = Color.Gold,
                Location = new Point(20, 16),
                Size = new Size(460, 28)
            });

            string now = (_musicIdx >= 0 && _musicIdx < _sim.State.MusicPlaylist.Count)
                ? Path.GetFileName(_sim.State.MusicPlaylist[_musicIdx])
                : "Stopped";
            p.Controls.Add(new Label { Text = string.Format("Now Playing: {0}  |  Tracks: {1}", now, _sim.State.MusicPlaylist.Count), Location = new Point(20, 52), Size = new Size(470, 24) });

            p.Controls.Add(MakeBtn("Import Music Folder (MP3/WAV)", 20, 86, 230, 34, delegate
            {
                using (var dlg = new FolderBrowserDialog())
                {
                    if (dlg.ShowDialog() == DialogResult.OK)
                    {
                        foreach (string ext in new[] { "*.mp3", "*.wav" })
                            foreach (string f in Directory.GetFiles(dlg.SelectedPath, ext))
                                if (!_sim.State.MusicPlaylist.Contains(f)) _sim.State.MusicPlaylist.Add(f);
                        BuildMusicScreen();
                    }
                }
            }, Color.FromArgb(40, 95, 145)));

            p.Controls.Add(MakeBtn("Play / Pause", 260, 86, 110, 34, ToggleMusicPlayPause));
            p.Controls.Add(MakeBtn("Next Track", 380, 86, 110, 34, PlayNextTrack));

            int y = 136;
            for (int i = 0; i < Math.Min(7, _sim.State.MusicPlaylist.Count); i++)
            {
                int idx = i;
                p.Controls.Add(MakeBtn(string.Format("{0}. {1}", i + 1, Path.GetFileName(_sim.State.MusicPlaylist[i])), 20, y, 470, 30, delegate { PlayTrack(idx); }));
                y += 36;
            }

            p.Controls.Add(MakeBtn("Shuffle: " + (_musicShuffle ? "ON" : "OFF"), 20, 410, 145, 34, delegate { _musicShuffle = !_musicShuffle; BuildMusicScreen(); }));
            p.Controls.Add(MakeBtn("Repeat: " + (_musicRepeat ? "ON" : "OFF"), 175, 410, 145, 34, delegate { _musicRepeat = !_musicRepeat; BuildMusicScreen(); }));
            p.Controls.Add(MakeBtn("Back", 330, 410, 160, 34, EnterDriving));
        }

        private void BuildSettingsScreen()
        {
            _screen = ScreenState.Settings;
            SetHudVisibility(false);
            var p = CreateOverlayPanel(460, 430, false);
            p.Controls.Add(new Label { Text = "SETTINGS (Offline Saved)", Font = new Font("Segoe UI", 13f, FontStyle.Bold), ForeColor = Color.Gold, Location = new Point(20, 16), Size = new Size(400, 28) });

            string[] qNames = { "Low", "Medium", "High", "Ultra" };
            string[] wNames = { "Clear Sunny", "Overcast", "Monsoon Rain", "Morning Fog" };

            p.Controls.Add(MakeBtn("Graphics Preset: " + qNames[_sim.State.QualityTier], 30, 62, 400, 36, delegate { _sim.State.QualityTier = (_sim.State.QualityTier + 1) % 4; BuildSettingsScreen(); }));
            p.Controls.Add(MakeBtn("Transmission: " + (_sim.State.ManualTransmission ? "Manual (Shift/Ctrl)" : "Automatic"), 30, 108, 400, 36, delegate { _sim.State.ManualTransmission = !_sim.State.ManualTransmission; BuildSettingsScreen(); }));
            p.Controls.Add(MakeBtn("Weather Preset: " + wNames[_sim.State.WeatherPreset], 30, 154, 400, 36, delegate { _sim.State.WeatherPreset = (_sim.State.WeatherPreset + 1) % 4; BuildSettingsScreen(); }));
            p.Controls.Add(MakeBtn(string.Format("Traffic Density: {0:0}%", _sim.State.TrafficDensity * 100), 30, 200, 400, 36, delegate { _sim.State.TrafficDensity = _sim.State.TrafficDensity >= 0.95f ? 0.25f : _sim.State.TrafficDensity + 0.25f; BuildSettingsScreen(); }));
            p.Controls.Add(MakeBtn(string.Format("Time of Day: {0:00.0} hrs (Cycle +3h)", _sim.State.TimeOfDayHours), 30, 246, 400, 36, delegate { _sim.State.TimeOfDayHours = (_sim.State.TimeOfDayHours + 3f) % 24f; BuildSettingsScreen(); }));
            p.Controls.Add(MakeBtn("Save Settings & Back", 30, 310, 400, 38, delegate { SaveStorage.Save("slot_0", _sim.State); BuildMenuScreen(); }, Color.FromArgb(32, 112, 62)));
        }

        private void BuildControlsScreen()
        {
            _screen = ScreenState.Controls;
            SetHudVisibility(false);
            var p = CreateOverlayPanel(480, 460, false);
            p.Controls.Add(new Label
            {
                Text = "DRIVING CONTROLS\n\n" +
                       "W / Up Arrow       : Accelerate\n" +
                       "S / Down Arrow     : Brake\n" +
                       "A / D (or Left/Right): Steer\n" +
                       "Space              : Air-Brake Handbrake\n" +
                       "R                  : Toggle Reverse Gear\n" +
                       "Shift / Ctrl       : Shift Up / Down (Manual)\n" +
                       "E                  : Refuel / Repair / Unload Cargo\n" +
                       "H                  : Dual-Tone Indian Horn\n" +
                       "L                  : Headlights\n" +
                       "Q / F              : Left / Right Turn Indicator\n" +
                       "K                  : Windshield Wipers\n" +
                       "C                  : Cycle 7 Cameras (incl. Cockpit)\n" +
                       "M                  : Open Tamil Nadu Map\n" +
                       "N                  : Next Music Track\n" +
                       "P / Esc            : Pause Menu",
                Font = new Font("Consolas", 9.5f),
                Location = new Point(22, 18),
                Size = new Size(430, 370)
            });
            p.Controls.Add(MakeBtn("Back to Main Menu", 22, 398, 200, 36, BuildMenuScreen));
        }

        private void BuildPauseScreen()
        {
            _screen = ScreenState.Paused;
            var p = CreateOverlayPanel(340, 340, false);
            p.Controls.Add(new Label { Text = "PAUSED", Font = new Font("Segoe UI", 15f, FontStyle.Bold), ForeColor = Color.Gold, Location = new Point(20, 16), Size = new Size(300, 32), TextAlign = ContentAlignment.MiddleCenter });
            p.Controls.Add(MakeBtn("Resume Driving", 35, 64, 270, 36, EnterDriving, Color.FromArgb(32, 112, 62)));
            p.Controls.Add(MakeBtn("Open Garage & Customize", 35, 110, 270, 36, BuildGarageScreen));
            p.Controls.Add(MakeBtn("Music Player", 35, 156, 270, 36, BuildMusicScreen));
            p.Controls.Add(MakeBtn("Save Progress (Slot 0)", 35, 202, 270, 36, delegate { SaveStorage.Save("slot_0", _sim.State); _sim.ShowToast("Game saved to Saves/slot_0.json!"); EnterDriving(); }));
            p.Controls.Add(MakeBtn("Main Menu", 35, 248, 270, 36, BuildMenuScreen));
        }

        private void BuildMapScreen()
        {
            _screen = ScreenState.MapOverlay;
            var p = CreateOverlayPanel(560, 500, false);
            p.Controls.Add(new Label { Text = "TAMIL NADU HIGHWAY NETWORK (13 Cities)", Font = new Font("Segoe UI", 12.5f, FontStyle.Bold), ForeColor = Color.Gold, Location = new Point(18, 12), Size = new Size(500, 26) });
            var mapPanel = new Panel { Location = new Point(18, 44), Size = new Size(520, 390), BackColor = Color.FromArgb(14, 24, 20) };
            mapPanel.Paint += delegate(object s, PaintEventArgs e)
            {
                var g = e.Graphics;
                Func<float, float, PointF> toPt = delegate(float wx, float wz) { return new PointF(140 + (wx + 700) * 0.11f, 360 - (wz + 2200) * 0.072f); };
                using (var roadPen = new Pen(Color.FromArgb(140, 160, 175), 2.5f))
                {
                    foreach (var r in _sim.Routes)
                    {
                        var a = _sim.CityMap[r.FromId];
                        var b = _sim.CityMap[r.ToId];
                        g.DrawLine(roadPen, toPt(a.X, a.Z), toPt(b.X, b.Z));
                    }
                }
                using (var font = new Font("Segoe UI", 8f, FontStyle.Bold))
                {
                    foreach (var c in _sim.Cities)
                    {
                        var pt = toPt(c.X, c.Z);
                        bool target = _sim.ActiveJob != null && _sim.ActiveJob.ToId == c.Id;
                        g.FillEllipse(target ? Brushes.LimeGreen : Brushes.Gold, pt.X - 4, pt.Y - 4, 8, 8);
                        g.DrawString(c.Name, font, Brushes.White, pt.X + 6, pt.Y - 6);
                    }
                    var tp = toPt(_sim.State.TruckX, _sim.State.TruckZ);
                    g.FillRectangle(Brushes.OrangeRed, tp.X - 5, tp.Y - 5, 10, 10);
                    g.DrawString("YOU", font, Brushes.OrangeRed, tp.X + 7, tp.Y - 6);
                }
            };
            p.Controls.Add(mapPanel);
            p.Controls.Add(MakeBtn("Close Map [M]", 18, 444, 180, 36, EnterDriving));
        }

        private void EnterDriving()
        {
            ClearMenuHost();
            _screen = ScreenState.Driving;
            SetHudVisibility(true);
            Focus();
        }

        private void SetHudVisibility(bool v)
        {
            _hudTopLeft.Visible = v;
            _hudBottomRight.Visible = v;
            _hudMusicBar.Visible = v;
            if (!v) _hudCenterPrompt.Visible = false;
        }

        private void PlayTrack(int idx)
        {
            if (_sim.State.MusicPlaylist.Count == 0) return;
            _musicIdx = ((idx % _sim.State.MusicPlaylist.Count) + _sim.State.MusicPlaylist.Count) % _sim.State.MusicPlaylist.Count;
            WinAudio.MciPlayMusic(_sim.State.MusicPlaylist[_musicIdx], (int)(_sim.State.MusicVolume * 1000));
            _musicPlaying = true;
            if (_screen == ScreenState.MusicPlayer) BuildMusicScreen();
        }

        private void ToggleMusicPlayPause()
        {
            if (_sim.State.MusicPlaylist.Count == 0) return;
            if (_musicIdx < 0) { PlayTrack(0); return; }
            if (_musicPlaying) { WinAudio.MciPause(); _musicPlaying = false; }
            else { WinAudio.MciResume(); _musicPlaying = true; }
            if (_screen == ScreenState.MusicPlayer) BuildMusicScreen();
        }

        private void PlayNextTrack()
        {
            if (_sim.State.MusicPlaylist.Count == 0) return;
            int next = _musicShuffle ? _rng.Next(_sim.State.MusicPlaylist.Count) : _musicIdx + 1;
            PlayTrack(next);
        }

        private void OnKeyDownHandler(object sender, KeyEventArgs e)
        {
            _keys.Add(e.KeyCode);
            if (_screen == ScreenState.Garage)
            {
                if (e.KeyCode == Keys.A || e.KeyCode == Keys.Left) _garageYaw -= 8f;
                if (e.KeyCode == Keys.D || e.KeyCode == Keys.Right) _garageYaw += 8f;
                return;
            }
            if (_screen == ScreenState.MapOverlay && (e.KeyCode == Keys.M || e.KeyCode == Keys.Escape)) { EnterDriving(); return; }
            if (_screen == ScreenState.Paused && (e.KeyCode == Keys.P || e.KeyCode == Keys.Escape)) { EnterDriving(); return; }
            if (_screen != ScreenState.Driving) return;

            if (e.KeyCode == Keys.P || e.KeyCode == Keys.Escape) { BuildPauseScreen(); return; }
            if (e.KeyCode == Keys.M) { BuildMapScreen(); return; }
            if (e.KeyCode == Keys.C) { _sim.CameraMode = (CamMode)(((int)_sim.CameraMode + 1) % 7); }
            if (e.KeyCode == Keys.Space)
            {
                _sim.Handbrake = !_sim.Handbrake;
                WinAudio.PlayOneShotWav(Path.Combine(_audioBaseDir, "SFX", "air_brake.wav"));
            }
            if (e.KeyCode == Keys.R && _sim.SpeedKmh < 10f) _sim.Gear = (_sim.Gear == -1) ? 1 : -1;
            if (e.KeyCode == Keys.L) _sim.Headlights = !_sim.Headlights;
            if (e.KeyCode == Keys.Q) { _sim.LeftBlinker = !_sim.LeftBlinker; if (_sim.LeftBlinker) _sim.RightBlinker = false; }
            if (e.KeyCode == Keys.F) { _sim.RightBlinker = !_sim.RightBlinker; if (_sim.RightBlinker) _sim.LeftBlinker = false; }
            if (e.KeyCode == Keys.K) _sim.Wipers = !_sim.Wipers;
            if (e.KeyCode == Keys.H) WinAudio.PlayOneShotWav(Path.Combine(_audioBaseDir, "SFX", "tn_horn.wav"));
            if (e.KeyCode == Keys.E) _sim.Interact();
            if (e.KeyCode == Keys.N) PlayNextTrack();
            if (e.KeyCode == Keys.F1) _showTutorial = !_showTutorial;
            if (_sim.State.ManualTransmission)
            {
                if (e.KeyCode == Keys.ShiftKey) _sim.Gear = Math.Min(6, _sim.Gear + 1);
                if (e.KeyCode == Keys.ControlKey) _sim.Gear = Math.Max(-1, _sim.Gear - 1);
            }
        }

        private void OnKeyUpHandler(object sender, KeyEventArgs e) { _keys.Remove(e.KeyCode); }

        private int _lastMouseX, _lastMouseY;
        private void OnMouseMoveHandler(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right || (e.Button == MouseButtons.Left && _screen == ScreenState.Garage))
            {
                int dx = e.X - _lastMouseX;
                int dy = e.Y - _lastMouseY;
                if (_screen == ScreenState.Garage) _garageYaw += dx * 0.6f;
                else if (_sim.CameraMode == CamMode.FreeOrbit)
                {
                    _sim.FreeYawDeg += dx * 0.45f;
                    _sim.FreePitchDeg = Math.Max(5f, Math.Min(65f, _sim.FreePitchDeg - dy * 0.3f));
                }
            }
            _lastMouseX = e.X;
            _lastMouseY = e.Y;
        }

        private void OnTick(object sender, EventArgs e)
        {
            double now = _clock.Elapsed.TotalSeconds;
            float dt = (float)(now - _lastTime);
            _lastTime = now;

            if (_screen == ScreenState.Driving)
            {
                bool throttle = _keys.Contains(Keys.W) || _keys.Contains(Keys.Up);
                bool brake = _keys.Contains(Keys.S) || _keys.Contains(Keys.Down);
                bool left = _keys.Contains(Keys.A) || _keys.Contains(Keys.Left);
                bool right = _keys.Contains(Keys.D) || _keys.Contains(Keys.Right);
                bool clutch = _keys.Contains(Keys.V);
                _sim.Step(dt, throttle, brake, left, right, clutch);
                UpdateHudText();
            }
            else if (_screen == ScreenState.Garage)
            {
                _garageYaw = (_garageYaw + dt * 14f) % 360f;
            }

            if (_musicPlaying && _musicRepeat && WinAudio.MciIsStopped())
            {
                PlayNextTrack();
            }

            WorldRenderer3D.Render(_sim, ClientSize.Width, ClientSize.Height, _screen == ScreenState.Garage, _garageYaw);
            GL.SwapBuffers(_hdc);
        }

        private void UpdateHudText()
        {
            string jobLine = _sim.ActiveJob != null
                ? string.Format("Cargo: {0} ({1:0.0} T)\nDestination: {2} | Reward: Rs. {3:N0}",
                    _sim.ActiveJob.CargoName, _sim.ActiveJob.WeightKg / 1000f, _sim.CityMap[_sim.ActiveJob.ToId].Name, _sim.ActiveJob.RewardInr)
                : "Free Drive | Press [P] for Jobs, Garage & Save";
            string tut = _showTutorial ? "\n[W/S] Drive  [A/D] Steer  [C] Cam  [H] Horn  [M] Map  [F1] Hide" : "";
            _hudTopLeft.Text = string.Format("TN TRUCK SIMULATOR  |  Balance: Rs. {0:N0}  |  Truck: {1}\n{2}{3}",
                _sim.State.BalanceInr, _sim.CurrentTruck.Name, jobLine, tut);

            string gearTxt = _sim.Gear == -1 ? "R" : (_sim.Gear == 0 ? "N" : _sim.Gear.ToString());
            _hudBottomRight.Text = string.Format(
                "SPEED : {0,3:0} km/h   GEAR: {1}\n" +
                "RPM   : {2,4:0}        TEMP: {3:0} C\n" +
                "FUEL  : {4,5:0.0} L   AIR : {5:0.0} bar\n" +
                "BODY  : {6,3:0}%       TYRE: {7:0}%\n" +
                "CAM   : {8}\n" +
                "LIGHTS: {9}  HB: {10}  WIPER: {11}",
                _sim.SpeedKmh, gearTxt, _sim.EngineRpm, _sim.EngineTempC,
                _sim.State.FuelLiters, _sim.AirBrakeBar, _sim.State.BodyCondition * 100f,
                _sim.State.TyreCondition * 100f, _sim.CameraMode,
                _sim.Headlights ? "ON" : "OFF", _sim.Handbrake ? "ON" : "OFF", _sim.Wipers ? "ON" : "OFF");

            string track = (_musicIdx >= 0 && _musicIdx < _sim.State.MusicPlaylist.Count)
                ? Path.GetFileNameWithoutExtension(_sim.State.MusicPlaylist[_musicIdx])
                : "Press [N] to play TN Folk / [P]->Music";
            _hudMusicBar.Text = "Music: " + track + "\n[N] Next Track | Offline Local MP3/WAV Supported";

            string banner = !string.IsNullOrEmpty(_sim.NearbyZonePrompt) ? _sim.NearbyZonePrompt : (_sim.ToastTimer > 0f ? _sim.StatusToast : "");
            _hudCenterPrompt.Visible = !string.IsNullOrEmpty(banner);
            _hudCenterPrompt.Text = banner;
        }

        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
