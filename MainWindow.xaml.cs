using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;

namespace DynamicImageDemo
{
    public partial class MainWindow : Window
    {
        public ViewModel ViewModel { get; set; }
        public ShareMemory ShareMemory { get; set; }

         public MainWindow()
        {
            InitializeComponent();

            // 初始化 ViewModel
            ViewModel = new ViewModel();

            // 設定 DataContext
            DataContext = ViewModel;

            // 傳入 ViewModel 初始化 ShareMemory
            ShareMemory = new ShareMemory(ViewModel);

            
            LoadImagesAndSetCenters();

            // 訂閱 ViewModel 的屬性變更事件
            ViewModel.PropertyChanged += ViewModel_PropertyChanged;

            // 訂閱事件
            ViewModel.PosXChanged += OnPosXChanged;
            ViewModel.PosCChanged += OnPosCChanged;
            ViewModel.PosYChanged += OnPosYChanged;
           
        }

        private void OnPosXChanged()
        {
            UpdateStretchImages1();
            UpdateStretchImages2();
            Console.WriteLine($"Stretch: tigger ");
        }

        private void OnPosCChanged()
        {
            UpdateAngleTransforms();
        }
        private void OnPosYChanged()
        {
            UpdateHorizontalTransforms();
        }


        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            this.Left = 0;
            this.Top = 0;
        }

        private void LoadImagesAndSetCenters()
        {
            // 設定每張圖片的路徑
            string[] imagePaths_1 = new string[]
            {
                @"D:\SRP02圖\New\底座轉台.png",
                @"D:\SRP02圖\New\X軸基座.png",
                @"D:\SRP02圖\New\X第2段調整.png", 
                @"D:\SRP02圖\New\X第1段調整.png", 
                @"D:\SRP02圖\New\上視Z柱1.png",
                @"D:\SRP02圖\New\X第2段Pallet.png"

            };
            string[] imagePaths_2 = new string[]
            {
                @"C:\Users\user1\Desktop\AX-8 倉儲機械手開發專案\圖庫\SRP圖\0106new\去背\底座轉台.png",
                @"C:\Users\user1\Desktop\AX-8 倉儲機械手開發專案\圖庫\SRP圖\0106new\去背\X軸基座.png",
                @"C:\Users\user1\Desktop\AX-8 倉儲機械手開發專案\圖庫\SRP圖\0106new\去背\X第2段調整.png",
                @"C:\Users\user1\Desktop\AX-8 倉儲機械手開發專案\圖庫\SRP圖\0106new\去背\X第1段調整.png",
                @"C:\Users\user1\Desktop\AX-8 倉儲機械手開發專案\圖庫\SRP圖\0106new\去背\上視Z柱1.png",
                @"C:\Users\user1\Desktop\AX-8 倉儲機械手開發專案\圖庫\SRP圖\0106new\去背\X第2段1.png"
            };

            // Image 控制項的參考清單
            Image[] images = { DynamicImage, DynamicImage1, DynamicImage2, DynamicImage3, DynamicImage4,DynamicImage5 };

            // 使用迴圈載入每張圖片並設定旋轉中心
            for (int i = 0; i < imagePaths_1.Length; i++)
            {
                LoadImage(imagePaths_1[i], images[i]);
            }
        }


        private void LoadImage(string imagePath, Image dynamicImage)
        {
            BitmapImage bitmap = new BitmapImage(new Uri(imagePath));
            //取得圖片尺寸
            double centerX = bitmap.PixelWidth / 2;
            double centerY = bitmap.PixelHeight / 2;

            if (!(dynamicImage.RenderTransform is TransformGroup transformGroup))
            {
                transformGroup = new TransformGroup();
                dynamicImage.RenderTransform = transformGroup;

                transformGroup.Children.Add(new TranslateTransform());
                transformGroup.Children.Add(new RotateTransform());
            }

            RotateTransform rotateTransform = (RotateTransform)transformGroup.Children[1];
            rotateTransform.CenterX = centerX;
            rotateTransform.CenterY = centerY;

            dynamicImage.Source = bitmap;

            // 初始化位置
            //UpdateHorizontalTransform(dynamicImage);
            //UpdateAngleTransform(dynamicImage);
        }

        private void UpdateHorizontalTransform(Image dynamicImage)
        {
            if (dynamicImage.RenderTransform is TransformGroup transformGroup)
            {
                RotateTransform rotateTransform = (RotateTransform)transformGroup.Children[1];
                TranslateTransform translateTransform = (TranslateTransform)transformGroup.Children[0];

                double radians = ViewModel.PosC * Math.PI / 180; // 將角度轉換為弧度

                // 檢查是否為第一張圖片
                if (dynamicImage == DynamicImage)
                {
                    // 第一張圖片不旋轉，Y 軸移動方向不變
                    ViewModel.TranslateX = ViewModel.PosY; // 直接使用 PosY
                    translateTransform.X = ViewModel.TranslateX;
                    //translateTransform.Y = 0;
                }
                else
                {
                    // 對於其他圖片，使用旋轉後的計算
                    ViewModel.TranslateX = ViewModel.PosY * Math.Cos(radians);
                    ViewModel.TranslateY = ViewModel.PosY * -Math.Sin(radians);
                    translateTransform.X = ViewModel.TranslateX;
                    translateTransform.Y = ViewModel.TranslateY;
                }
                //translateTransform.Y = ViewModel.PosY * -Math.Sin(radians);

                // 計算新的平移值
                /*
                ViewModel.TranslateX = ViewModel.PosY * Math.Cos(radians);
                ViewModel.TranslateY = ViewModel.PosY * -Math.Sin(radians);
                translateTransform.X = ViewModel.PosY * Math.Cos(radians);
                translateTransform.Y = ViewModel.PosY * -Math.Sin(radians);
                */
            }
        }
        private void UpdateAngleTransform(Image dynamicImage)
        {
            if (dynamicImage.RenderTransform is TransformGroup transformGroup)
            {
                RotateTransform rotateTransform = (RotateTransform)transformGroup.Children[1];
                TranslateTransform translateTransform = (TranslateTransform)transformGroup.Children[0];
                double radians = ViewModel.PosC * Math.PI / 180; // 將角度轉換為弧度

                // 檢查是否為第一張圖片
                if (dynamicImage == DynamicImage)
                {
                    // 第一張圖片不旋轉，Y 軸移動方向不變
                    ViewModel.TranslateX = ViewModel.PosY; // 直接使用 PosY
                    translateTransform.X = ViewModel.TranslateX;
                    //translateTransform.Y = 0;
                }
                else
                {
                    // 對於其他圖片，使用旋轉後的計算
                    ViewModel.TranslateX = ViewModel.PosY * Math.Cos(radians);
                    ViewModel.TranslateY = ViewModel.PosY * -Math.Sin(radians);
                    translateTransform.X = ViewModel.TranslateX;
                    translateTransform.Y = ViewModel.TranslateY;
                }

                rotateTransform.Angle = ViewModel.PosC;
            }
        }

        private void UpdateStretchImages(Image dynamicImage, bool isSecondImage)
        {
            if (dynamicImage.RenderTransform is TransformGroup transformGroup)
            {
                RotateTransform rotateTransform = (RotateTransform)transformGroup.Children[1];
                TranslateTransform translateTransform = (TranslateTransform)transformGroup.Children[0];

                double radians = ViewModel.PosC * Math.PI / 180; // 將角度轉換為弧度

                // 計算新的平移值

                double S1_X = Math.Cos(radians); 
                double S1_Y = -Math.Sin(radians);

                Console.WriteLine($"Y: {ViewModel.PosY}");
                Console.WriteLine($"s1_X: {S1_X}");
                Console.WriteLine($"S1_Y: {S1_Y}");


                // 根據 isSecondImage 參數決定使用的計算方式
                double ansX = isSecondImage ? ViewModel.PosX * -Math.Cos(radians) : ViewModel.PosX * 2 * -Math.Cos(radians);
                double ansY = isSecondImage ? ViewModel.PosX * Math.Sin(radians) : ViewModel.PosX * 2 * Math.Sin(radians);
                Console.WriteLine($"ansX: {ansX}");
                Console.WriteLine($"ansY: {ansY}");

                // 旋轉矩陣公式
                ViewModel.TranslateX = (ansX + S1_X) * Math.Cos(radians) - ansY * Math.Sin(radians);
                ViewModel.TranslateY = (ansX + S1_Y) * Math.Sin(radians) + ansY * Math.Cos(radians);

                translateTransform.X = ViewModel.TranslateX + ViewModel.PosY * Math.Cos(radians); 
                translateTransform.Y = ViewModel.TranslateY - ViewModel.PosY * Math.Sin(radians);
                Console.WriteLine($"PosX updated to: {translateTransform.X}");
                Console.WriteLine($"PosY updated to: {translateTransform.Y}");
            }
        }


        private void UpdateHorizontalTransforms()
        {
            Image[] images = { DynamicImage, DynamicImage1, DynamicImage2, DynamicImage3, DynamicImage4, DynamicImage5 };
            foreach (var image in images)
            {
                UpdateHorizontalTransform(image); // 更新所有圖片的變換
            }
        }
        private void UpdateAngleTransforms()
        {
            Image[] images = {DynamicImage1, DynamicImage2, DynamicImage3, DynamicImage4, DynamicImage5 };
            foreach (var image in images)
            {
                UpdateAngleTransform(image); // 僅對非第一張圖片更新角度
            }
        }

        private void UpdateStretchImages1()
        {
            // 更新X第1段的位置
            UpdateStretchImages(DynamicImage2, false);
            UpdateStretchImages(DynamicImage5, false);
        }
     
        private void UpdateStretchImages2()
        {
            // 更新X第2段的的位置
            UpdateStretchImages(DynamicImage3, true);
           
        }





        private void AngleInputBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                SetAngleFromInput();
            }
        }
        private void SetAngleButton_Click(object sender, RoutedEventArgs e)
        {
            SetAngleFromInput();
        }
        private void SetAngleFromInput()
        {
            if (double.TryParse(AngleInputBox.Text, out double angle))
            {
                ViewModel.PosC = angle; // 更新角度
            }
            else
            {
                MessageBox.Show("請輸入有效的數字角度。", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }



        private void HorizontalInputBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                SetHorizontalFromInput();
            }
        }
        private void SetHorizontalButton_Click(object sender, RoutedEventArgs e)
        {
            SetHorizontalFromInput();
        }
        private void SetHorizontalFromInput()
        {
            if (double.TryParse(HorizontalInputBox.Text, out double horizontal))
            {
                ViewModel.PosY = horizontal; // 更新位置
            }
            else
            {
                MessageBox.Show("請輸入有效的數字。", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }



        private void StretchInputBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                SetStretchFromInput();
            }
        }
        private void SetStretchButton_Click(object sender, RoutedEventArgs e)
        {
            SetStretchFromInput();
        }
        private void SetStretchFromInput()
        {
            if (double.TryParse(StretchInputBox.Text, out double Stretch))
            {
                ViewModel.PosX = Stretch; // 更新
                Console.WriteLine($"Stretch: {Stretch}");
            }
            else
            {
                MessageBox.Show("請輸入有效的數字。", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }




        //右鍵關閉程式
        private void Window_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            ContextMenu contextMenu = this.ContextMenu;
            contextMenu.IsOpen = true;
        }
        private void CloseMenuItem_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
        private void MinimizeMenuItem_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized; // 將窗口狀態設置為最小化
        }

        private void ViewModel_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            // 檢查變更的屬性是否是 Screenminimized
            if (e.PropertyName == nameof(ViewModel.Screenminimized))
            {
                // 根據 Screenminimized 的值改變窗口狀態
                this.WindowState = ViewModel.Screenminimized ? WindowState.Minimized : WindowState.Normal;
            }
        }

    }
}