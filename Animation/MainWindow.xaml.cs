using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using System.Threading.Tasks;

namespace Animation
{
    public partial class MainWindow : Window
    {

        public enum AppState
        {
            Idle,
            Typing
        }

        private AppState _currentState = AppState.Idle;

        public AppState CurrentState
        {
            get => _currentState;
            set
            {
                if (_currentState == value) return;
                _currentState = value;
                ApplyState();
            }
        }

        DispatcherTimer blueBlinkTimer = new DispatcherTimer();
        DispatcherTimer sunnyBlinkTimer = new DispatcherTimer();
        DispatcherTimer blueFocusBlinkTimer = new DispatcherTimer();
        DispatcherTimer sunnyFocusBlinkTimer = new DispatcherTimer();
        Random rand = new Random();

        private double maxRadius = 8;
        private double time = 0;
        private bool isPasswordVisible = false;

        public MainWindow()
        {
            blueBlinkTimer.Interval = TimeSpan.FromSeconds(rand.Next(2, 5));
            blueBlinkTimer.Tick += BlueBlinkTick;
            blueBlinkTimer.Start();

            blueFocusBlinkTimer.Interval = TimeSpan.FromSeconds(3);
            blueFocusBlinkTimer.Tick += BlueFocusBlinkTick;

            sunnyFocusBlinkTimer.Interval = TimeSpan.FromSeconds(4);
            sunnyFocusBlinkTimer.Tick += SunnyFocusBlinkTick;

            sunnyBlinkTimer.Interval = TimeSpan.FromSeconds(4); // fixed 4s
            sunnyBlinkTimer.Tick += SunnyBlinkTick;
            sunnyBlinkTimer.Start();

            InitializeComponent();


        }
        //base positions
        double leftBaseX = 370;
        double rightBaseX = 420;
        double baseY = 570;

        //Blue
        double blueLeftBaseX = 240;
        double blueRightBaseX = 312;
        double blueBaseY = 390;
        //Blue mouth
        double blueMouthBaseX = 275;
        double blueMouthBaseY = 430;

        //Sunny
        double sunnyLeftBaseX = 142;
        double sunnyRightBaseX = 212;
        double sunnyBaseY = 790;
        //Sunny mouth
        double sunnyMouthBaseX = 170;
        double sunnyMouthBaseY = 820;

        //Orange
        double orangeLeftBaseX = 470;
        double orangeRightBaseX = 550;
        double orangeBaseY = 650;
        //Orange mouth
        double orangeMouthBaseX = 470;
        double orangeMouthBaseY = 690;  // was 650 — same as eyes!
        private void Window_MouseMove(object sender, MouseEventArgs e)
        {
            if (CurrentState == AppState.Typing)
                return; // 🔥 STOP ALL EYE MOVEMENT
            Point mouse = e.GetPosition(MainCanvas);

            // Blacky
            MoveSocketAndPupil(LeftEyeSocket, LeftPupil, leftBaseX, baseY, mouse);
            MoveSocketAndPupil(RightEyeSocket, RightPupil, rightBaseX, baseY, mouse);

            // Blue 
            MoveSocketAndPupil(BlueLeftEyeSocket, BlueLeftPupil, blueLeftBaseX, blueBaseY, mouse);
            MoveSocketAndPupil(BlueRightEyeSocket, BlueRightPupil, blueRightBaseX, blueBaseY, mouse);
            MoveBlueMouth(mouse);

            // Sunny
            MovePupilOnly(SunnyLeftPupil, sunnyLeftBaseX, sunnyBaseY, mouse);
            MovePupilOnly(SunnyRightPupil, sunnyRightBaseX, sunnyBaseY, mouse);
            MoveSunnyMouth(mouse);

            //Orange
            MoveOrangePupil(OrangeLeftPupil, orangeLeftBaseX, orangeBaseY, mouse);
            MoveOrangePupil(OrangeRightPupil, orangeRightBaseX, orangeBaseY, mouse);
            MoveOrangeMouth(mouse);

            // Visibility logic
            UpdateOrangeVisibility();
            UpdateBlueBlinkPosition();
            UpdateSunnyBlinkPosition();
            //SetTypingState(true);
        }

        private async void BlueFocusBlinkTick(object sender, EventArgs e)
        {
            if (CurrentState != AppState.Typing) return;

            // CLOSE
            BlueFocusLeftEye.Visibility = Visibility.Hidden;
            BlueFocusRightEye.Visibility = Visibility.Hidden;

            // 🔥 HIDE SOCKETS TOO
            BlueFocusLeftEyeSocket.Visibility = Visibility.Hidden;
            BlueFocusRightEyeSocket.Visibility = Visibility.Hidden;

            BlueFocusLeftBlink.Visibility = Visibility.Visible;
            BlueFocusRightBlink.Visibility = Visibility.Visible;

            await Task.Delay(120);

            // OPEN
            BlueFocusLeftBlink.Visibility = Visibility.Collapsed;
            BlueFocusRightBlink.Visibility = Visibility.Collapsed;

            // 🔥 RESTORE SOCKETS
            BlueFocusLeftEyeSocket.Visibility = Visibility.Visible;
            BlueFocusRightEyeSocket.Visibility = Visibility.Visible;

            BlueFocusLeftEye.Visibility = Visibility.Visible;
            BlueFocusRightEye.Visibility = Visibility.Visible;
        }

        private async void SunnyFocusBlinkTick(object sender, EventArgs e)
        {
            if (CurrentState != AppState.Typing) return;

            SunnyFocusLeftEye.Visibility = Visibility.Hidden;
            SunnyFocusRightEye.Visibility = Visibility.Hidden;

            SunnyFocusLeftBlink.Visibility = Visibility.Visible;
            SunnyFocusRightBlink.Visibility = Visibility.Visible;

            await Task.Delay(140);

            SunnyFocusLeftBlink.Visibility = Visibility.Collapsed;
            SunnyFocusRightBlink.Visibility = Visibility.Collapsed;

            SunnyFocusLeftEye.Visibility = Visibility.Visible;
            SunnyFocusRightEye.Visibility = Visibility.Visible;
        }

        private void MoveEyesOffScreen()
        {
            double off = -2000;

            // Blacky
            Canvas.SetLeft(LeftEyeSocket, off);
            Canvas.SetLeft(RightEyeSocket, off);
            Canvas.SetLeft(LeftPupil, off);
            Canvas.SetLeft(RightPupil, off);

            // Blue
            Canvas.SetLeft(BlueLeftEyeSocket, off);
            Canvas.SetLeft(BlueRightEyeSocket, off);
            Canvas.SetLeft(BlueLeftPupil, off);
            Canvas.SetLeft(BlueRightPupil, off);

            // Sunny
            Canvas.SetLeft(SunnyLeftPupil, off);
            Canvas.SetLeft(SunnyRightPupil, off);

            // Orange
            Canvas.SetLeft(OrangeLeftPupil, off);
            Canvas.SetLeft(OrangeRightPupil, off);
        }

        private void ApplyState()
        {
            if (CurrentState == AppState.Typing)
            {
                CityBuddiesImage.Visibility = Visibility.Collapsed;
                BuddiesTextFieldsImage.Visibility = Visibility.Visible;

                // 🔥 Hide animated face
                SetFaceVisible(false);

                // 🔥 Show focus faces
                SetFocusFacesVisible(true);

                blueBlinkTimer.Stop();
                sunnyBlinkTimer.Stop();

                // START focus blinking
                blueFocusBlinkTimer.Start();
                sunnyFocusBlinkTimer.Start();
            }
            else
            {
                CityBuddiesImage.Visibility = Visibility.Visible;
                BuddiesTextFieldsImage.Visibility = Visibility.Collapsed;

                // 🔥 Show animated face
                SetFaceVisible(true);

                // 🔥 Hide focus faces
                SetFocusFacesVisible(false);

                if (!blueBlinkTimer.IsEnabled) blueBlinkTimer.Start();
                if (!sunnyBlinkTimer.IsEnabled) sunnyBlinkTimer.Start();

                // STOP focus blinking
                blueFocusBlinkTimer.Stop();
                sunnyFocusBlinkTimer.Stop();

                // Ensure blink images hidden
                BlueFocusLeftBlink.Visibility = Visibility.Collapsed;
                BlueFocusRightBlink.Visibility = Visibility.Collapsed;
                SunnyFocusLeftBlink.Visibility = Visibility.Collapsed;
                SunnyFocusRightBlink.Visibility = Visibility.Collapsed;

            }

            if (CurrentState == AppState.Idle)
            {
                Window_MouseMove(this, new MouseEventArgs(Mouse.PrimaryDevice, 0)
                {
                    RoutedEvent = MouseMoveEvent
                });
            }
        }

        private void SetFocusFacesVisible(bool visible)
        {
            var state = visible ? Visibility.Visible : Visibility.Collapsed;

            // Blue sockets
            BlueFocusLeftEyeSocket.Visibility = state;
            BlueFocusRightEyeSocket.Visibility = state;

            // Blue pupils
            BlueFocusLeftEye.Visibility = state;
            BlueFocusRightEye.Visibility = state;

            // Sunny
            SunnyFocusLeftEye.Visibility = state;
            SunnyFocusRightEye.Visibility = state;
        }

        private void SetFaceVisible(bool visible)
        {
            var state = visible ? Visibility.Visible : Visibility.Hidden;

            // Blacky
            LeftEyeSocket.Visibility = state;
            RightEyeSocket.Visibility = state;
            LeftPupil.Visibility = state;
            RightPupil.Visibility = state;

            // Blue
            BlueLeftEyeSocket.Visibility = state;
            BlueRightEyeSocket.Visibility = state;
            BlueLeftPupil.Visibility = state;
            BlueRightPupil.Visibility = state;
            BlueMouth.Visibility = state;

            // Sunny
            SunnyLeftPupil.Visibility = state;
            SunnyRightPupil.Visibility = state;
            SunnyMouth.Visibility = state;

            // Orange
            OrangeLeftPupil.Visibility = state;
            OrangeRightPupil.Visibility = state;
            OrangeMouth.Visibility = state;
        }

        /*private void SetTypingState(bool isTyping)
        {
            // Switch background images
            CityBuddiesImage.Visibility = isTyping
                ? Visibility.Collapsed
                : Visibility.Visible;

            BuddiesTextFieldsImage.Visibility = isTyping
                ? Visibility.Visible
                : Visibility.Collapsed;

            // NEW: control eyes
            SetAllEyesVisible(!isTyping);
        }*/

        private void Input_GotFocus(object sender, RoutedEventArgs e)
        {
            CurrentState = AppState.Typing;
        }

        private void Input_LostFocus(object sender, RoutedEventArgs e)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                bool stillInsideForm = LoginCard.IsKeyboardFocusWithin;

                CurrentState = stillInsideForm
                    ? AppState.Typing
                    : AppState.Idle;

            }), DispatcherPriority.Background);
        }


        private void UsernameBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UsernamePlaceholder.Visibility =
                string.IsNullOrWhiteSpace(UsernameBox.Text)
                ? Visibility.Visible
                : Visibility.Collapsed;

            UsernameError.Text = "";

            bool isTyping =
                !string.IsNullOrWhiteSpace(UsernameBox.Text) ||
                !string.IsNullOrWhiteSpace(PasswordBox.Password) ||
                !string.IsNullOrWhiteSpace(PasswordTextBox.Text);

            
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (!isPasswordVisible)
                PasswordTextBox.Text = PasswordBox.Password;

            PasswordPlaceholder.Visibility =
                string.IsNullOrWhiteSpace(PasswordBox.Password)
                ? Visibility.Visible
                : Visibility.Collapsed;

            PasswordError.Text = "";

            bool isTyping =
                !string.IsNullOrWhiteSpace(UsernameBox.Text) ||
                !string.IsNullOrWhiteSpace(PasswordBox.Password) ||
                !string.IsNullOrWhiteSpace(PasswordTextBox.Text);

           
        }

        private void PasswordTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            PasswordBox.Password = PasswordTextBox.Text;

            PasswordPlaceholder.Visibility =
                string.IsNullOrWhiteSpace(PasswordTextBox.Text)
                ? Visibility.Visible
                : Visibility.Collapsed;

            bool isTyping =
                !string.IsNullOrWhiteSpace(UsernameBox.Text) ||
                !string.IsNullOrWhiteSpace(PasswordTextBox.Text);

            
        }

        private async void Login_Click(object sender, RoutedEventArgs e)
        {
            // Clear errors
            UsernameError.Text = "";
            PasswordError.Text = "";

            bool hasError = false;

            // 🔹 Validate username
            if (string.IsNullOrWhiteSpace(UsernameBox.Text))
            {
                UsernameError.Text = "Username is required";
                hasError = true;
            }

            // 🔹 Validate password
            if (string.IsNullOrWhiteSpace(PasswordBox.Password))
            {
                PasswordError.Text = "Password is required";
                hasError = true;
            }

            if (hasError) return;

            // 🔹 Show loading
            LoadingOverlay.Visibility = Visibility.Visible;

            // Fake delay (simulate login)
            await Task.Delay(1500);

            LoadingOverlay.Visibility = Visibility.Collapsed;

            // 🔥 FAKE LOGIN CHECK (you control this)
            if (UsernameBox.Text == "admin" && PasswordBox.Password == "1234")
            {
                // SUCCESS
                ShowMessage("Login successful ✅", "#2E7D32");
            }
            else
            {
                // ERROR
                ShowMessage("Invalid credentials ❌", "#D93025");
            }
        }

        private void TogglePassword_Click(object sender, RoutedEventArgs e)
        {
            if (isPasswordVisible)
            {
                // Hide password
                PasswordBox.Password = PasswordTextBox.Text;
                PasswordBox.Visibility = Visibility.Visible;
                PasswordTextBox.Visibility = Visibility.Collapsed;
                ToggleIcon.Text = "👁";
            }
            else
            {
                // Show password
                PasswordTextBox.Text = PasswordBox.Password;
                PasswordBox.Visibility = Visibility.Collapsed;
                PasswordTextBox.Visibility = Visibility.Visible;
                ToggleIcon.Text = "🙈";
            }

            isPasswordVisible = !isPasswordVisible;
        }

        private void ShowMessage(string message, string color)
        {
            UsernameError.Text = message;
            UsernameError.Foreground = (SolidColorBrush)new BrushConverter().ConvertFromString(color);

            PasswordError.Text = "";
        }

        private Point GetSocketCenter(Image socket)
        {
            return new Point(
                Canvas.GetLeft(socket) + socket.Width / 2,
                Canvas.GetTop(socket) + socket.Height / 2
            );
        }

        private void MovePupil(Image pupil, Point center, Point mouse)
        {
            double dx = mouse.X - center.X;
            double dy = mouse.Y - center.Y;

            double distance = Math.Sqrt(dx * dx + dy * dy);

            if (distance > maxRadius)
            {
                double scale = maxRadius / distance;
                dx *= scale;
                dy *= scale;
            }

            Canvas.SetLeft(pupil, center.X + dx - pupil.Width / 2);
            Canvas.SetTop(pupil, center.Y + dy - pupil.Height / 2);
        }

        private void OnFrame(object sender, EventArgs e)
        {
            time += 0.03;

            double offsetX = Math.Cos(time) * 5;
            double offsetY = Math.Sin(time) * 3;

            // Move LEFT socket
            Canvas.SetLeft(LeftEyeSocket, 350 + offsetX);
            Canvas.SetTop(LeftEyeSocket, 570 + offsetY);

            // Move RIGHT socket
            Canvas.SetLeft(RightEyeSocket, 380 + offsetX);
            Canvas.SetTop(RightEyeSocket, 570 + offsetY);
        }

        private void MoveSocketAndPupil(Image socket, Image pupil, double baseX, double baseY, Point mouse)
        {
            double centerX = baseX + socket.Width / 2;
            double centerY = baseY + socket.Height / 2;

            double dx = mouse.X - centerX;
            double dy = mouse.Y - centerY;

            double distance = Math.Sqrt(dx * dx + dy * dy);

            if (distance > 0)
            {
                dx /= distance;
                dy /= distance;
            }

            //Scale movement based on socket size
            double socketRadiusX = socket.Width * 0.3;
            double socketRadiusY = socket.Height * 0.25;

            double newSocketX = baseX + dx * socketRadiusX;
            double newSocketY = baseY + dy * socketRadiusY;

            Canvas.SetLeft(socket, newSocketX);
            Canvas.SetTop(socket, newSocketY);

            double newCenterX = newSocketX + socket.Width / 2;
            double newCenterY = newSocketY + socket.Height / 2;

            double pupilDx = mouse.X - newCenterX;
            double pupilDy = mouse.Y - newCenterY;

            double pupilDistance = Math.Sqrt(pupilDx * pupilDx + pupilDy * pupilDy);

            // Scale pupil range too
            double pupilMax = socket.Width * 0.25;

            if (pupilDistance > pupilMax)
            {
                double scale = pupilMax / pupilDistance;
                pupilDx *= scale;
                pupilDy *= scale;
            }

            Canvas.SetLeft(pupil, newCenterX + pupilDx - pupil.Width / 2);
            Canvas.SetTop(pupil, newCenterY + pupilDy - pupil.Height / 2);
        }

        private void MovePupilOnly(Image pupil, double baseX, double baseY, Point mouse)
        {
            double centerX = baseX + pupil.Width / 2;
            double centerY = baseY + pupil.Height / 2;

            double dx = mouse.X - centerX;
            double dy = mouse.Y - centerY;

            double distance = Math.Sqrt(dx * dx + dy * dy);

            if (distance > 0)
            {
                dx /= distance;
                dy /= distance;
            }

            // 🔥 DIFFERENT limits = oval
            double maxX = 34; // wider
            double maxY = 26;  // shorter

            double moveX = dx * maxX;
            double moveY = dy * maxY;

            Canvas.SetLeft(pupil, centerX + moveX - pupil.Width / 2);
            Canvas.SetTop(pupil, centerY + moveY - pupil.Height / 2);
        }

        private void UpdateOrangeVisibility()
        {
            double leftX = Canvas.GetLeft(OrangeLeftPupil);
            double rightX = Canvas.GetLeft(OrangeRightPupil);

            // LEFT pupil disappears when too far left
            if (leftX < 440)
                OrangeLeftPupil.Visibility = Visibility.Hidden;
            else
                OrangeLeftPupil.Visibility = Visibility.Visible;

            // RIGHT pupil disappears when too far right
            if (rightX > 600)
                OrangeRightPupil.Visibility = Visibility.Hidden;
            else
                OrangeRightPupil.Visibility = Visibility.Visible;
        }

        private void MoveOrangePupil(Image pupil, double baseX, double baseY, Point mouse)
        {
            double centerX = baseX + pupil.Width / 2;
            double centerY = baseY + pupil.Height / 2;

            double dx = mouse.X - centerX;
            double dy = mouse.Y - centerY;

            double distance = Math.Sqrt(dx * dx + dy * dy);

            if (distance > 0)
            {
                dx /= distance;
                dy /= distance;
            }

            //Orange-specific oval (wider)
            double maxX = 90;
            double maxY = 30;

            double moveX = dx * maxX;
            double moveY = dy * maxY;

            Canvas.SetLeft(pupil, centerX + moveX - pupil.Width / 2);
            Canvas.SetTop(pupil, centerY + moveY - pupil.Height / 2);
        }

        private void MoveBlueMouth(Point mouse)
        {
            double centerX = blueMouthBaseX + BlueMouth.Width / 2;
            double centerY = blueMouthBaseY + BlueMouth.Height / 2;

            double dx = mouse.X - centerX;
            double dy = mouse.Y - centerY;

            double distance = Math.Sqrt(dx * dx + dy * dy);

            if (distance > 0)
            {
                dx /= distance;
                dy /= distance;
            }

            double maxX = 20; // how far left/right
            double maxY = 12; // how high arc goes

            double moveX = dx * maxX;
            double moveY;

            // ARC when moving UP
            if (dy < 0)
            {
                double normalizedX = moveX / maxX; // -1 to 1

                // semi-circle curve
                moveY = -Math.Sqrt(1 - normalizedX * normalizedX) * maxY;
            }
            else
            {
                // normal downward movement
                moveY = dy * maxY;
            }

            Canvas.SetLeft(BlueMouth, centerX + moveX - BlueMouth.Width / 2);
            Canvas.SetTop(BlueMouth, centerY + moveY - BlueMouth.Height / 2);
        }

        private void MoveSunnyMouth(Point mouse)
        {
            double centerX = sunnyMouthBaseX + SunnyMouth.Width / 2;
            double centerY = sunnyMouthBaseY + SunnyMouth.Height / 2;

            double dx = mouse.X - centerX;
            double dy = mouse.Y - centerY;

            double distance = Math.Sqrt(dx * dx + dy * dy);

            if (distance > 0)
            {
                dx /= distance;
                dy /= distance;
            }

            // Sunny = wider + softer movement
            double maxX = 25;
            double maxY = 10;

            double moveX = dx * maxX;
            double moveY;

            if (dy < 0) // upward → arc
            {
                double normalizedX = moveX / maxX;
                moveY = -Math.Sqrt(1 - normalizedX * normalizedX) * maxY;
            }
            else
            {
                moveY = dy * maxY;
            }

            Canvas.SetLeft(SunnyMouth, centerX + moveX - SunnyMouth.Width / 2);
            Canvas.SetTop(SunnyMouth, centerY + moveY - SunnyMouth.Height / 2);
        }

        private void MoveOrangeMouth(Point mouse)
        {
            double centerX = orangeMouthBaseX + OrangeMouth.Width / 2;
            double centerY = orangeMouthBaseY + OrangeMouth.Height / 2;

            double dx = mouse.X - centerX;
            double dy = mouse.Y - centerY;

            double distance = Math.Sqrt(dx * dx + dy * dy);

            if (distance > 0)
            {
                dx /= distance;
                dy /= distance;
            }

            // 🔥 Orange = very wide, flat arc
            double maxX = 80; // wide movement (head turn feel)
            double maxY = 6;  // flatter arc

            double moveX = dx * maxX;
            double moveY;

            if (dy < 0) // upward → arc
            {
                double normalizedX = moveX / maxX;
                moveY = -Math.Sqrt(1 - normalizedX * normalizedX) * maxY;
            }
            else
            {
                moveY = dy * maxY;
            }

            Canvas.SetLeft(OrangeMouth, centerX + moveX - OrangeMouth.Width / 2);
            Canvas.SetTop(OrangeMouth, centerY + moveY - OrangeMouth.Height / 2);
        }

        private async void BlueBlinkTick(object sender, EventArgs e)
        {
            if (CurrentState == AppState.Typing) return;
            // CLOSE both eyes
            SetBlueEyesVisible(false);
            BlueLeftBlink.Visibility = Visibility.Visible;
            BlueRightBlink.Visibility = Visibility.Visible;

            await Task.Delay(120);

            // OPEN
            BlueLeftBlink.Visibility = Visibility.Collapsed;
            BlueRightBlink.Visibility = Visibility.Collapsed;
            if (CurrentState != AppState.Typing)
                SetBlueEyesVisible(true);

            // 🔥 Double blink
            if (rand.Next(0, 3) == 0)
            {
                await Task.Delay(80);

                SetBlueEyesVisible(false);
                BlueLeftBlink.Visibility = Visibility.Visible;
                BlueRightBlink.Visibility = Visibility.Visible;

                await Task.Delay(100);

                BlueLeftBlink.Visibility = Visibility.Collapsed;
                BlueRightBlink.Visibility = Visibility.Collapsed;
                if (CurrentState != AppState.Typing)
                    SetBlueEyesVisible(true);
            }

            blueBlinkTimer.Interval = TimeSpan.FromSeconds(rand.Next(2, 5));
        }
        private void UpdateBlueBlinkPosition()
                {
                    // Get centers of both sockets
                    double leftX = Canvas.GetLeft(BlueLeftEyeSocket);
                    double leftY = Canvas.GetTop(BlueLeftEyeSocket);

                    double rightX = Canvas.GetLeft(BlueRightEyeSocket);
                    double rightY = Canvas.GetTop(BlueRightEyeSocket);

                    // Position blink centered between both eyes
                    double centerX = (leftX + rightX) / 2;
                    double centerY = (leftY + rightY) / 2;

            // LEFT
            Canvas.SetLeft(BlueLeftBlink, Canvas.GetLeft(BlueLeftEyeSocket));
            Canvas.SetTop(BlueLeftBlink, Canvas.GetTop(BlueLeftEyeSocket));

            // RIGHT
            Canvas.SetLeft(BlueRightBlink, Canvas.GetLeft(BlueRightEyeSocket));
            Canvas.SetTop(BlueRightBlink, Canvas.GetTop(BlueRightEyeSocket));
        }

        private void SetBlueEyesVisible(bool visible)
        {
            var state = visible ? Visibility.Visible : Visibility.Hidden;

            BlueLeftEyeSocket.Visibility = state;
            BlueRightEyeSocket.Visibility = state;
            BlueLeftPupil.Visibility = state;
            BlueRightPupil.Visibility = state;
        }

        private async void SunnyBlinkTick(object sender, EventArgs e)
        {
            if (CurrentState == AppState.Typing) return;
            // CLOSE
            SetSunnyEyesVisible(false);
            SunnyLeftBlink.Visibility = Visibility.Visible;
            SunnyRightBlink.Visibility = Visibility.Visible;

            await Task.Delay(140); // slightly slower than Blue

            // OPEN
            SunnyLeftBlink.Visibility = Visibility.Collapsed;
            SunnyRightBlink.Visibility = Visibility.Collapsed;
            SetSunnyEyesVisible(true);

            // 🔥 Random double blink
            if (rand.Next(0, 3) == 0)
            {
                await Task.Delay(100);

                SetSunnyEyesVisible(false);
                SunnyLeftBlink.Visibility = Visibility.Visible;
                SunnyRightBlink.Visibility = Visibility.Visible;

                await Task.Delay(120);

                SunnyLeftBlink.Visibility = Visibility.Collapsed;
                SunnyRightBlink.Visibility = Visibility.Collapsed;
                SetSunnyEyesVisible(true);
            }
        }

        private void SetSunnyEyesVisible(bool visible)
        {
            var state = visible ? Visibility.Visible : Visibility.Hidden;

            SunnyLeftPupil.Visibility = state;
            SunnyRightPupil.Visibility = state;
        }

        private void UpdateSunnyBlinkPosition()
        {
            Canvas.SetLeft(SunnyLeftBlink, Canvas.GetLeft(SunnyLeftPupil));
            Canvas.SetTop(SunnyLeftBlink, Canvas.GetTop(SunnyLeftPupil));

            Canvas.SetLeft(SunnyRightBlink, Canvas.GetLeft(SunnyRightPupil));
            Canvas.SetTop(SunnyRightBlink, Canvas.GetTop(SunnyRightPupil));
        }



    }
}