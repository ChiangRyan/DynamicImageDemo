using DynamicImageDemo;
using System;
using System.IO.MemoryMappedFiles;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;


namespace DynamicImageDemo

{
    public class ShareMemory : IDisposable
    {
        private MemoryMappedFile MMF_Write, MMF_Read;
        private MemoryMappedViewAccessor AccessorWrite, AccessorRead;
        //private MainWindow mainWindow;
        private ViewModel ViewModel;

        public StrFromCodesys ParaFromCodesys;
        private StrToCodesys ParaToCodesys;
 

        [StructLayout(LayoutKind.Sequential)]
        public struct StrFromCodesys
        {
            internal bool Screenminimized;
            internal bool Palletstatus;
            internal int iOut;
            internal double fOut;

            internal double PosX;
            internal double PosZ;
            internal double PosC;
            internal double PosY;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct StrToCodesys
        {
            internal bool bIn;
            internal int iIn;
            internal double fIn1;
            internal double fIn2;
        }

        public ShareMemory(ViewModel viewModel)
        {
            InitMemory();
            Task.Run(Read); // 開始非同步讀取共享內存的數據
            this.ViewModel = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
        }

        public async Task ShowErrorMessageAsync(string message)
        {
            await Task.Delay(3000); // 等待3秒鐘後自動關閉

            Application.Current.Dispatcher.Invoke(() =>
            {
                MessageBox.Show(message, "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
            });
        }



        public bool InitMemory()
        {
            bool initialized = false;

            while (!initialized)
            {
                try
                {
                    MMF_Write = MemoryMappedFile.OpenExisting("Global\\" + "CODESYS_MEMORY_READ", MemoryMappedFileRights.ReadWrite);
                    AccessorWrite = MMF_Write.CreateViewAccessor(0, Marshal.SizeOf(typeof(StrToCodesys)), MemoryMappedFileAccess.ReadWrite);

                    MMF_Read = MemoryMappedFile.OpenExisting("Global\\" + "CODESYS_MEMORY_WRITE", MemoryMappedFileRights.ReadWrite);
                    AccessorRead = MMF_Read.CreateViewAccessor(0, Marshal.SizeOf(typeof(StrFromCodesys)), MemoryMappedFileAccess.ReadWrite);

                    // 初始化成功
                    initialized = true;
                }
                catch (Exception)
                {
                    //ShowErrorMessageAsync("無法初始化共享記憶體：" + ex.Message).Wait(); // 等待錯誤訊息顯示完畢

                    // 進行重試初始化
                    if (MMF_Write == null)
                    {
                        MMF_Write = MemoryMappedFile.CreateOrOpen("Global\\CODESYS_MEMORY_READ", 1024);
                        if (MMF_Write != null)
                        {
                            AccessorWrite = MMF_Write.CreateViewAccessor(0, Marshal.SizeOf(typeof(StrToCodesys)), MemoryMappedFileAccess.Write);
                        }
                    }
                    if (MMF_Read == null)
                    {
                        MMF_Read = MemoryMappedFile.CreateOrOpen("Global\\CODESYS_MEMORY_WRITE", 1024);
                        if (MMF_Read != null)
                        {
                            AccessorRead = MMF_Read.CreateViewAccessor(0, Marshal.SizeOf(typeof(StrFromCodesys)), MemoryMappedFileAccess.Read);
                        }
                    }
                }
            }

            return initialized;
        }



        public void Read()
        {
            while (true)
            {
                try
                {
                    //Thread.Sleep(10);
                    AccessorRead.Read(0, out ParaFromCodesys); // 读取Codesys的数据
                    Thread.Sleep(10);

                    // 在這裡處理從 CODESYS 讀取的數據，例如更新 UI 或執行其他操作
                    // Dispatcher.Invoke 用於在主執行緒上執行操作
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        // 在此處更新 UI 或執行其他操作
                        ViewModel.Screenminimized = ParaFromCodesys.Screenminimized;
                        ViewModel.Palletstatus = ParaFromCodesys.Palletstatus;
                        ViewModel.IOutValue = ParaFromCodesys.iOut;
                        ViewModel.FOutValue = ParaFromCodesys.fOut;

                        ViewModel.PosX = ParaFromCodesys.PosX;
                        ViewModel.PosZ = ParaFromCodesys.PosZ;
                        ViewModel.PosC = ParaFromCodesys.PosC;
                        ViewModel.PosY = ParaFromCodesys.PosY;
                    });
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        public void Write(bool bIn0Value, int iInValue)
        {
            ParaToCodesys.bIn = bIn0Value;
            ParaToCodesys.iIn = iInValue;
            AccessorWrite.Write(0, ref ParaToCodesys); // 將數據寫入 CODESYS
        }
        public void Writepos(Double fIn1Value)
        {
            ParaToCodesys.fIn1 = fIn1Value;
            AccessorWrite.Write(0, ref ParaToCodesys); // 將數據寫入 CODESYS
        }

        public void Dispose()
        {
            AccessorWrite?.Dispose();
            AccessorRead?.Dispose();
            MMF_Write?.Dispose();
            MMF_Read?.Dispose();
        }
    }
}
