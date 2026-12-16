using System;

namespace TNTruckPreview
{
    /// <summary>
    /// Hardware-accelerated 3D OpenGL renderer for Tamil Nadu highways, coconut palms,
    /// petrol bunks, toll plazas, left-hand Indian traffic, and the customizable Indian lorry.
    /// </summary>
    internal static class WorldRenderer3D
    {
        public static void Render(TruckSimEngine sim, int width, int height, bool garagePreviewMode, float garageYaw)
        {
            if (width <= 0 || height <= 0) return;
            GL.glViewport(0, 0, width, height);

            // Dynamic Sky Color based on TimeOfDay & Weather
            float h = sim.State.TimeOfDayHours;
            float dayF = Math.Max(0f, Math.Min(1f, (float)Math.Sin(((h - 6f) / 12f) * Math.PI)));
            float rainDim = sim.State.WeatherPreset == 2 ? 0.55f : (sim.State.WeatherPreset == 1 ? 0.78f : 1f);
            float skyR = (0.06f + 0.42f * dayF) * rainDim;
            float skyG = (0.09f + 0.62f * dayF) * rainDim;
            float skyB = (0.18f + 0.78f * dayF) * rainDim;
            if (h > 17f && h < 19.2f) { skyR += 0.18f; skyG += 0.06f; } // Golden Tamil Nadu sunset

            GL.glClearColor(skyR, skyG, skyB, 1f);
            GL.glClear(GL.GL_COLOR_BUFFER_BIT | GL.GL_DEPTH_BUFFER_BIT);

            GL.glEnable(GL.GL_DEPTH_TEST);
            GL.glEnable(GL.GL_LIGHTING);
            GL.glEnable(GL.GL_LIGHT0);
            GL.glEnable(GL.GL_COLOR_MATERIAL);
            GL.glEnable(GL.GL_NORMALIZE);

            // Fog for Morning Fog or Monsoon Rain
            if (sim.State.WeatherPreset == 2 || sim.State.WeatherPreset == 3)
            {
                GL.glEnable(GL.GL_FOG);
                GL.glFogi(GL.GL_FOG_MODE, GL.GL_EXP2);
                GL.glFogf(GL.GL_FOG_DENSITY, sim.State.WeatherPreset == 3 ? 0.011f : 0.0055f);
                GL.glFogfv(GL.GL_FOG_COLOR, new[] { skyR, skyG, skyB, 1f });
            }
            else
            {
                GL.glDisable(GL.GL_FOG);
            }

            GL.glMatrixMode(GL.GL_PROJECTION);
            GL.glLoadIdentity();
            GL.SetPerspective(60.0, (double)width / height, 0.2, 950.0);

            GL.glMatrixMode(GL.GL_MODELVIEW);
            GL.glLoadIdentity();

            if (garagePreviewMode)
            {
                float rad = garageYaw * (float)Math.PI / 180f;
                float ex = (float)Math.Sin(rad) * 10.5f;
                float ez = (float)Math.Cos(rad) * 10.5f;
                GL.LookAt(ex, 4.2f, ez, 0f, 1.5f, 0f, 0f, 1f, 0f);
                SetupSunLight(0.85f);
                DrawGarageStage();
                GL.glPushMatrix();
                DrawIndianTruck(sim, true);
                GL.glPopMatrix();
                return;
            }

            SetupCamera(sim);
            SetupSunLight(0.25f + 0.75f * dayF);

            // Ground Plane centered on truck so it extends infinitely
            DrawGround(sim);

            // Continuous Tamil Nadu Highway Network + Coconut Groves + Toll Plazas
            DrawRoadsAndScenery(sim);

            // City Hubs (Petrol Bunks, Garages, Delivery Beacons)
            DrawCityHubs(sim);

            // Left-Hand Indian Traffic
            DrawTraffic(sim);

            // Player Customizable Truck
            GL.glPushMatrix();
            GL.glTranslatef(sim.State.TruckX, sim.State.TruckY, sim.State.TruckZ);
            GL.glRotatef(sim.State.TruckYaw, 0f, 1f, 0f);
            GL.glRotatef(sim.SuspensionPitchDeg, 1f, 0f, 0f);
            GL.glRotatef(sim.SuspensionRollDeg, 0f, 0f, 1f);
            DrawIndianTruck(sim, false);
            GL.glPopMatrix();

            // Rain Streaks
            if (sim.State.WeatherPreset == 2)
                DrawRain(sim);
        }

        private static void SetupSunLight(float intensity)
        {
            GL.glLightfv(GL.GL_LIGHT0, GL.GL_AMBIENT, new[] { 0.32f * intensity, 0.32f * intensity, 0.35f * intensity, 1f });
            GL.glLightfv(GL.GL_LIGHT0, GL.GL_DIFFUSE, new[] { 0.85f * intensity, 0.82f * intensity, 0.76f * intensity, 1f });
            GL.glLightfv(GL.GL_LIGHT0, GL.GL_POSITION, new[] { 0.4f, 0.9f, 0.3f, 0f });
        }

        private static void SetupCamera(TruckSimEngine sim)
        {
            float tx = sim.State.TruckX, ty = sim.State.TruckY, tz = sim.State.TruckZ;
            float yaw = sim.State.TruckYaw * (float)Math.PI / 180f;
            float fx = (float)Math.Sin(yaw), fz = (float)Math.Cos(yaw);
            float rx = (float)Math.Cos(yaw), rz = -(float)Math.Sin(yaw);

            switch (sim.CameraMode)
            {
                case CamMode.DriverCockpit:
                    GL.LookAt(tx + rx * 0.48f + fx * 1.92f, ty + 2.15f, tz + rz * 0.48f + fz * 1.92f,
                              tx + rx * 0.48f + fx * 22f, ty + 1.85f, tz + rz * 0.48f + fz * 22f, 0f, 1f, 0f);
                    break;
                case CamMode.Dashboard:
                    GL.LookAt(tx + rx * 0.42f + fx * 2.45f, ty + 1.92f, tz + rz * 0.42f + fz * 2.45f,
                              tx + rx * 0.42f + fx * 25f, ty + 1.65f, tz + rz * 0.42f + fz * 25f, 0f, 1f, 0f);
                    break;
                case CamMode.FrontExterior:
                    GL.LookAt(tx + fx * 5.4f, ty + 2.2f, tz + fz * 5.4f, tx, ty + 1.4f, tz, 0f, 1f, 0f);
                    break;
                case CamMode.RearExterior:
                    GL.LookAt(tx - fx * 6.5f, ty + 2.6f, tz - fz * 6.5f, tx + fx * 8f, ty + 1.5f, tz + fz * 8f, 0f, 1f, 0f);
                    break;
                case CamMode.Trailer:
                    GL.LookAt(tx - fx * 13f + rx * 3.2f, ty + 4.4f, tz - fz * 13f + rz * 3.2f, tx + fx * 2f, ty + 1.5f, tz + fz * 2f, 0f, 1f, 0f);
                    break;
                case CamMode.FreeOrbit:
                    float fy = (sim.State.TruckYaw + sim.FreeYawDeg) * (float)Math.PI / 180f;
                    float dist = 12f;
                    float ox = tx - (float)Math.Sin(fy) * dist;
                    float oz = tz - (float)Math.Cos(fy) * dist;
                    float oy = ty + 1.8f + (float)Math.Sin(sim.FreePitchDeg * Math.PI / 180.0) * 6.5f;
                    GL.LookAt(ox, oy, oz, tx, ty + 1.5f, tz, 0f, 1f, 0f);
                    break;
                default: // Follow
                    GL.LookAt(tx - fx * 11.5f, ty + 4.6f, tz - fz * 11.5f, tx + fx * 6f, ty + 1.6f, tz + fz * 6f, 0f, 1f, 0f);
                    break;
            }
        }

        private static void DrawGarageStage()
        {
            DrawBox(0f, -0.15f, 0f, 18f, 0.3f, 18f, 0.22f, 0.24f, 0.28f);
            DrawBox(0f, 0.02f, 0f, 9f, 0.04f, 11f, 0.32f, 0.34f, 0.38f);
        }

        private static void DrawGround(TruckSimEngine sim)
        {
            float cx = sim.State.TruckX, cz = sim.State.TruckZ;
            GL.glBegin(GL.GL_QUADS);
            GL.glNormal3f(0f, 1f, 0f);
            GL.glColor3f(0.22f, 0.42f, 0.18f); // Tamil Nadu lush green/terracotta delta earth
            GL.glVertex3f(cx - 750f, -0.05f, cz - 750f);
            GL.glVertex3f(cx + 750f, -0.05f, cz - 750f);
            GL.glVertex3f(cx + 750f, -0.05f, cz + 750f);
            GL.glVertex3f(cx - 750f, -0.05f, cz + 750f);
            GL.glEnd();
        }

        private static void DrawRoadsAndScenery(TruckSimEngine sim)
        {
            bool wet = sim.State.WeatherPreset == 2;
            float roadTone = wet ? 0.12f : 0.20f;

            foreach (var r in sim.Routes)
            {
                var a = sim.CityMap[r.FromId];
                var b = sim.CityMap[r.ToId];

                // Cull far routes (> 1100m away) for smooth 60fps on any PC
                float midX = (a.X + b.X) * 0.5f, midZ = (a.Z + b.Z) * 0.5f;
                float dx = b.X - a.X, dz = b.Z - a.Z;
                float len = (float)Math.Sqrt(dx * dx + dz * dz);
                float distToMid = (float)Math.Sqrt((midX - sim.State.TruckX) * (midX - sim.State.TruckX) + (midZ - sim.State.TruckZ) * (midZ - sim.State.TruckZ));
                if (distToMid > len * 0.5f + 750f) continue;

                float yaw = (float)(Math.Atan2(dx, dz) * 180.0 / Math.PI);
                GL.glPushMatrix();
                GL.glTranslatef(midX, 0.02f, midZ);
                GL.glRotatef(yaw, 0f, 1f, 0f);

                // Asphalt highway ribbon (+12m overlap at junctions for zero gaps)
                DrawBox(0f, 0f, 0f, 12.2f, 0.06f, len + 12f, roadTone, roadTone, roadTone + 0.02f);
                // White shoulder markings
                DrawBox(-5.6f, 0.04f, 0f, 0.22f, 0.02f, len + 8f, 0.88f, 0.88f, 0.88f);
                DrawBox(5.6f, 0.04f, 0f, 0.22f, 0.02f, len + 8f, 0.88f, 0.88f, 0.88f);
                // Center dashed yellow divider
                int dashes = Math.Max(4, (int)(len / 18f));
                for (int d = -dashes / 2; d <= dashes / 2; d++)
                {
                    float zOff = d * 18f;
                    // Only draw props/dashes near camera
                    float wx = midX + (float)Math.Sin(yaw * Math.PI / 180.0) * zOff;
                    float wz = midZ + (float)Math.Cos(yaw * Math.PI / 180.0) * zOff;
                    if (Math.Abs(wx - sim.State.TruckX) + Math.Abs(wz - sim.State.TruckZ) > 520f) continue;

                    DrawBox(0f, 0.04f, zOff, 0.24f, 0.02f, 7.5f, 0.96f, 0.78f, 0.14f);

                    if (d % 3 == 0)
                    {
                        DrawCoconutPalm(-9.2f, zOff);
                        DrawCoconutPalm(9.2f, zOff);
                    }
                    if (d % 7 == 0)
                    {
                        // Indian Yellow/White NH Milestone
                        DrawBox(7.2f, 0.45f, zOff, 0.55f, 0.9f, 0.26f, 0.95f, 0.95f, 0.95f);
                        DrawBox(7.2f, 0.85f, zOff, 0.56f, 0.26f, 0.27f, 0.95f, 0.76f, 0.08f);
                    }
                }

                // Mid-route Toll Plaza
                if (Math.Abs(midX - sim.State.TruckX) + Math.Abs(midZ - sim.State.TruckZ) < 420f)
                {
                    DrawBox(-6.5f, 2.5f, 0f, 0.9f, 5.0f, 2.8f, 0.88f, 0.86f, 0.82f);
                    DrawBox(6.5f, 2.5f, 0f, 0.9f, 5.0f, 2.8f, 0.88f, 0.86f, 0.82f);
                    DrawBox(0f, 5.4f, 0f, 15.2f, 1.0f, 4.2f, 0.12f, 0.38f, 0.72f);
                }

                GL.glPopMatrix();
            }
        }

        private static void DrawCoconutPalm(float x, float z)
        {
            DrawBox(x, 4.0f, z, 0.36f, 8.0f, 0.36f, 0.44f, 0.30f, 0.18f);
            DrawBox(x + 1.3f, 7.9f, z, 2.4f, 0.22f, 0.6f, 0.14f, 0.56f, 0.16f);
            DrawBox(x - 1.3f, 7.9f, z, 2.4f, 0.22f, 0.6f, 0.14f, 0.56f, 0.16f);
            DrawBox(x, 7.9f, z + 1.3f, 0.6f, 0.22f, 2.4f, 0.16f, 0.60f, 0.18f);
            DrawBox(x, 7.9f, z - 1.3f, 0.6f, 0.22f, 2.4f, 0.16f, 0.60f, 0.18f);
        }

        private static void DrawCityHubs(TruckSimEngine sim)
        {
            foreach (var c in sim.Cities)
            {
                if (Math.Abs(c.X - sim.State.TruckX) + Math.Abs(c.Z - sim.State.TruckZ) > 650f) continue;

                GL.glPushMatrix();
                GL.glTranslatef(c.X, c.Elevation, c.Z);

                // Roundabout / Hub asphalt pad
                DrawBox(0f, 0.03f, 0f, 38f, 0.06f, 38f, 0.22f, 0.22f, 0.25f);

                // Petrol Bunk (+20, +14) - Red/Orange Indian Oil style canopy
                if (c.HasFuel)
                {
                    DrawBox(20f, 4.4f, 14f, 8.5f, 0.7f, 6.0f, 0.92f, 0.28f, 0.10f);
                    DrawBox(16.8f, 2.2f, 14f, 0.45f, 4.4f, 0.45f, 0.92f, 0.92f, 0.92f);
                    DrawBox(23.2f, 2.2f, 14f, 0.45f, 4.4f, 0.45f, 0.92f, 0.92f, 0.92f);
                    DrawBox(20f, 1.0f, 14f, 2.2f, 1.8f, 0.9f, 0.95f, 0.78f, 0.15f);
                }

                // Service Garage (-20, -14) - Blue Workshop
                if (c.HasGarage)
                {
                    DrawBox(-20f, 2.5f, -14f, 8.0f, 5.0f, 9.0f, 0.14f, 0.46f, 0.82f);
                }

                // Active Delivery Target Beacon
                if (sim.ActiveJob != null && sim.ActiveJob.ToId == c.Id)
                {
                    DrawBox(0f, 6.0f, 0f, 1.2f, 12.0f, 1.2f, 0.18f, 0.95f, 0.30f);
                    DrawBox(0f, 0.08f, 0f, 9.0f, 0.08f, 9.0f, 0.18f, 0.88f, 0.28f);
                }

                GL.glPopMatrix();
            }
        }

        private static void DrawTraffic(TruckSimEngine sim)
        {
            int limit = Math.Max(2, (int)(sim.Traffic.Count * sim.State.TrafficDensity));
            for (int i = 0; i < limit; i++)
            {
                var car = sim.Traffic[i];
                if (Math.Abs(car.X - sim.State.TruckX) + Math.Abs(car.Z - sim.State.TruckZ) > 450f) continue;

                GL.glPushMatrix();
                GL.glTranslatef(car.X, car.Y, car.Z);
                GL.glRotatef(car.YawDeg, 0f, 1f, 0f);

                if (car.Kind == "TNSTCBus")
                {
                    DrawBox(0f, 1.55f, 0f, 2.4f, 2.8f, 9.2f, 0.10f, 0.35f, 0.78f);
                    DrawBox(0f, 2.45f, 0f, 2.42f, 0.35f, 9.22f, 0.95f, 0.95f, 0.95f);
                }
                else if (car.Kind == "Auto")
                {
                    DrawBox(0f, 0.9f, 0f, 1.3f, 1.5f, 2.4f, 0.96f, 0.82f, 0.08f);
                    DrawBox(0f, 1.55f, -0.1f, 1.25f, 0.35f, 2.1f, 0.12f, 0.12f, 0.12f);
                }
                else if (car.Kind == "Bike")
                {
                    DrawBox(0f, 0.65f, 0f, 0.55f, 1.0f, 1.85f, 0.20f, 0.20f, 0.24f);
                }
                else if (car.Kind == "Tractor")
                {
                    DrawBox(0f, 1.1f, 0f, 1.8f, 1.8f, 3.4f, 0.82f, 0.16f, 0.12f);
                }
                else if (car.Kind == "Lorry")
                {
                    DrawBox(0f, 1.6f, 0.8f, 2.25f, 2.4f, 2.2f, 0.88f, 0.42f, 0.10f);
                    DrawBox(0f, 1.5f, -1.6f, 2.3f, 2.1f, 4.2f, 0.35f, 0.25f, 0.16f);
                }
                else
                {
                    DrawBox(0f, 0.8f, 0f, 1.75f, 1.35f, 4.0f, 0.88f, 0.88f, 0.92f);
                }

                GL.glPopMatrix();
            }
        }

        private static void DrawIndianTruck(TruckSimEngine sim, bool isPreview)
        {
            var p = sim.State.Customization;
            var spec = sim.CurrentTruck;

            // Chassis rails & diesel tank
            DrawBox(-0.45f, 0.72f, -0.3f, 0.18f, 0.24f, 6.8f, 0.15f, 0.15f, 0.17f);
            DrawBox(0.45f, 0.72f, -0.3f, 0.18f, 0.24f, 6.8f, 0.15f, 0.15f, 0.17f);
            DrawBox(-0.85f, 0.68f, 0.55f, 0.44f, 0.44f, 1.1f, 0.25f, 0.25f, 0.28f);

            // Cab (Customizable Primary Color + Secondary Decorative Stripe)
            DrawBox(0f, 1.55f, 1.95f, 2.26f, 1.52f, 1.72f, p.CabR, p.CabG, p.CabB);
            DrawBox(0f, 1.12f, 2.95f, 2.08f, 0.72f, 0.65f, p.CabR, p.CabG, p.CabB);
            DrawBox(0f, 1.45f, 1.95f, 2.30f, 0.22f, 1.76f, p.StripeR, p.StripeG, p.StripeB);
            // Front Grille & Windshield
            DrawBox(0f, 1.05f, 3.29f, 1.45f, 0.52f, 0.06f, 0.78f, 0.80f, 0.84f);
            DrawBox(0f, 1.92f, 2.82f, 1.92f, 0.62f, 0.08f, 0.18f, 0.28f, 0.36f);
            // Decorative Sun Visor / Name Board
            DrawBox(0f, 2.28f, 2.86f, 2.24f, 0.20f, 0.36f, p.StripeR, p.StripeG, p.StripeB);
            // Roof Carrier Crown
            DrawBox(0f, 2.40f, 1.95f, 2.10f, 0.18f, 1.55f, p.StripeR, p.StripeG, p.StripeB);

            // Steering wheel visible from cockpit/preview!
            GL.glPushMatrix();
            GL.glTranslatef(0.48f, 1.68f, 2.42f);
            GL.glRotatef(-sim.SteerAngleDeg * 4f, 0f, 0f, 1f);
            DrawBox(0f, 0f, 0f, 0.42f, 0.07f, 0.07f, 0.12f, 0.12f, 0.12f);
            DrawBox(0f, 0f, 0f, 0.07f, 0.42f, 0.07f, 0.12f, 0.12f, 0.12f);
            GL.glPopMatrix();

            // Windshield wipers
            float wAng = sim.Wipers ? (float)Math.Sin(sim.WiperPhase) * 32f : 0f;
            GL.glPushMatrix();
            GL.glTranslatef(0.45f, 1.62f, 2.88f);
            GL.glRotatef(wAng, 0f, 0f, 1f);
            DrawBox(0f, 0.25f, 0f, 0.04f, 0.48f, 0.04f, 0.08f, 0.08f, 0.08f);
            GL.glPopMatrix();

            // Front Bumper Variants (0=Standard, 1=Heavy Bullbar, 2=Chrome Guard)
            if (p.BumperVariant == 1)
            {
                DrawBox(0f, 0.68f, 3.35f, 2.42f, 0.36f, 0.28f, 0.18f, 0.18f, 0.20f);
                DrawBox(0f, 1.02f, 3.38f, 2.15f, 0.18f, 0.16f, p.StripeR, p.StripeG, p.StripeB);
            }
            else if (p.BumperVariant == 2)
            {
                DrawBox(0f, 0.66f, 3.34f, 2.38f, 0.30f, 0.24f, 0.85f, 0.87f, 0.90f);
            }
            else
            {
                DrawBox(0f, 0.66f, 3.32f, 2.34f, 0.26f, 0.20f, p.StripeR, p.StripeG, p.StripeB);
            }

            // Roof Lights Variants
            if (p.RoofLightVariant >= 1)
            {
                DrawBox(-0.65f, 2.55f, 2.55f, 0.22f, 0.18f, 0.20f, 1.0f, 0.92f, 0.4f);
                DrawBox(0.65f, 2.55f, 2.55f, 0.22f, 0.18f, 0.20f, 1.0f, 0.92f, 0.4f);
            }
            if (p.RoofLightVariant == 2)
            {
                DrawBox(-0.22f, 2.55f, 2.55f, 0.22f, 0.18f, 0.20f, 1.0f, 0.92f, 0.4f);
                DrawBox(0.22f, 2.55f, 2.55f, 0.22f, 0.18f, 0.20f, 1.0f, 0.92f, 0.4f);
            }

            // Headlights & Indicators
            float hl = sim.Headlights ? 1.0f : 0.45f;
            DrawBox(-0.82f, 0.98f, 3.29f, 0.26f, 0.18f, 0.06f, hl, hl, hl * 0.75f);
            DrawBox(0.82f, 0.98f, 3.29f, 0.26f, 0.18f, 0.06f, hl, hl, hl * 0.75f);
            bool blink = Math.Sin(sim.BlinkPhase * Math.PI) > 0;
            if (sim.LeftBlinker && blink) DrawBox(-1.05f, 0.98f, 3.29f, 0.16f, 0.16f, 0.08f, 1f, 0.7f, 0f);
            if (sim.RightBlinker && blink) DrawBox(1.05f, 0.98f, 3.29f, 0.16f, 0.16f, 0.08f, 1f, 0.7f, 0f);

            // Cargo Bed / Tanker / Container based on Truck Category
            if (spec.Category == "Tanker Truck")
            {
                DrawBox(0f, 1.75f, -1.35f, 2.1f, 1.45f, 4.5f, 0.88f, 0.88f, 0.90f);
                DrawBox(0f, 1.75f, -1.35f, 2.14f, 0.28f, 4.52f, p.CabR, p.CabG, p.CabB);
            }
            else if (spec.Category == "Container Truck")
            {
                DrawBox(0f, 1.95f, -1.45f, 2.38f, 1.95f, 4.75f, 0.14f, 0.42f, 0.76f);
            }
            else
            {
                // High-rail wooden/painted Tamil Nadu goods body
                DrawBox(0f, 1.02f, -1.35f, 2.34f, 0.20f, 4.55f, 0.35f, 0.22f, 0.12f);
                DrawBox(-1.12f, 1.78f, -1.35f, 0.12f, 1.32f, 4.55f, p.CabR * 0.85f, p.CabG * 0.85f, p.CabB * 0.85f);
                DrawBox(1.12f, 1.78f, -1.35f, 0.12f, 1.32f, 4.55f, p.CabR * 0.85f, p.CabG * 0.85f, p.CabB * 0.85f);
                DrawBox(0f, 1.78f, 0.86f, 2.34f, 1.32f, 0.12f, p.StripeR, p.StripeG, p.StripeB);
                DrawBox(0f, 1.75f, -3.56f, 2.34f, 1.26f, 0.12f, p.StripeR, p.StripeG, p.StripeB);
                // Loaded cargo visual
                if (sim.ActiveJob != null && !isPreview)
                {
                    DrawBox(0f, 1.62f, -1.35f, 1.92f, 0.95f, 3.65f, 0.78f, 0.56f, 0.24f);
                }
            }

            // Wheels (2, 3, or 4 axles)
            float rimR = p.RimVariant == 1 ? 0.84f : (p.RimVariant == 2 ? 0.20f : 0.95f);
            float rimG = p.RimVariant == 1 ? 0.86f : (p.RimVariant == 2 ? 0.20f : 0.76f);
            float rimB = p.RimVariant == 1 ? 0.88f : (p.RimVariant == 2 ? 0.22f : 0.12f);

            DrawWheel(-1.05f, 0.52f, 2.15f, sim.SteerAngleDeg, sim.WheelSpinDeg, rimR, rimG, rimB);
            DrawWheel(1.05f, 0.52f, 2.15f, sim.SteerAngleDeg, sim.WheelSpinDeg, rimR, rimG, rimB);
            DrawWheel(-1.05f, 0.52f, -2.15f, 0f, sim.WheelSpinDeg, rimR, rimG, rimB);
            DrawWheel(1.05f, 0.52f, -2.15f, 0f, sim.WheelSpinDeg, rimR, rimG, rimB);

            if (spec.Axles >= 3)
            {
                DrawWheel(-1.05f, 0.52f, -0.95f, 0f, sim.WheelSpinDeg, rimR, rimG, rimB);
                DrawWheel(1.05f, 0.52f, -0.95f, 0f, sim.WheelSpinDeg, rimR, rimG, rimB);
            }
            if (spec.Axles >= 4)
            {
                DrawWheel(-1.05f, 0.52f, -3.25f, 0f, sim.WheelSpinDeg, rimR, rimG, rimB);
                DrawWheel(1.05f, 0.52f, -3.25f, 0f, sim.WheelSpinDeg, rimR, rimG, rimB);
            }
        }

        private static void DrawWheel(float x, float y, float z, float steerDeg, float spinDeg, float rR, float rG, float rB)
        {
            GL.glPushMatrix();
            GL.glTranslatef(x, y, z);
            GL.glRotatef(steerDeg, 0f, 1f, 0f);
            GL.glRotatef(spinDeg, 1f, 0f, 0f);
            DrawBox(0f, 0f, 0f, 0.34f, 1.02f, 1.02f, 0.12f, 0.12f, 0.14f);
            DrawBox(0f, 0f, 0f, 0.36f, 0.52f, 0.52f, rR, rG, rB);
            GL.glPopMatrix();
        }

        private static void DrawRain(TruckSimEngine sim)
        {
            GL.glDisable(GL.GL_LIGHTING);
            GL.glLineWidth(1.2f);
            GL.glBegin(GL.GL_LINES);
            GL.glColor3f(0.72f, 0.80f, 0.92f);
            float tx = sim.State.TruckX, ty = sim.State.TruckY, tz = sim.State.TruckZ;
            for (int i = 0; i < 160; i++)
            {
                float rx = tx + ((i * 37 % 60) - 30);
                float rz = tz + ((i * 53 % 60) - 30);
                float ry = ty + 20f - ((sim.RainPhase * 24f + i * 1.3f) % 22f);
                GL.glVertex3f(rx, ry, rz);
                GL.glVertex3f(rx - 0.15f, ry - 1.2f, rz);
            }
            GL.glEnd();
            GL.glEnable(GL.GL_LIGHTING);
        }

        private static void DrawBox(float cx, float cy, float cz, float sx, float sy, float sz, float r, float g, float b)
        {
            float hx = sx * 0.5f, hy = sy * 0.5f, hz = sz * 0.5f;
            float x0 = cx - hx, x1 = cx + hx;
            float y0 = cy - hy, y1 = cy + hy;
            float z0 = cz - hz, z1 = cz + hz;

            GL.glColor3f(r, g, b);
            GL.glBegin(GL.GL_QUADS);

            GL.glNormal3f(0f, 0f, 1f);
            GL.glVertex3f(x0, y0, z1); GL.glVertex3f(x1, y0, z1); GL.glVertex3f(x1, y1, z1); GL.glVertex3f(x0, y1, z1);

            GL.glNormal3f(0f, 0f, -1f);
            GL.glVertex3f(x1, y0, z0); GL.glVertex3f(x0, y0, z0); GL.glVertex3f(x0, y1, z0); GL.glVertex3f(x1, y1, z0);

            GL.glNormal3f(0f, 1f, 0f);
            GL.glVertex3f(x0, y1, z1); GL.glVertex3f(x1, y1, z1); GL.glVertex3f(x1, y1, z0); GL.glVertex3f(x0, y1, z0);

            GL.glNormal3f(0f, -1f, 0f);
            GL.glVertex3f(x0, y0, z0); GL.glVertex3f(x1, y0, z0); GL.glVertex3f(x1, y0, z1); GL.glVertex3f(x0, y0, z1);

            GL.glNormal3f(1f, 0f, 0f);
            GL.glVertex3f(x1, y0, z1); GL.glVertex3f(x1, y0, z0); GL.glVertex3f(x1, y1, z0); GL.glVertex3f(x1, y1, z1);

            GL.glNormal3f(-1f, 0f, 0f);
            GL.glVertex3f(x0, y0, z0); GL.glVertex3f(x0, y0, z1); GL.glVertex3f(x0, y1, z1); GL.glVertex3f(x0, y1, z0);

            GL.glEnd();
        }
    }
}
