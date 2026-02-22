using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;


namespace Messenger
{
    public partial class MainWindow : Window
    {

        const string serverIP = "192.168.0.107";
        const short serverPort = 3344;

        bool isListening = false;
        IPEndPoint serverEndPoint;
        UdpClient client = new UdpClient();
        private readonly OpenFileDialog Dialog;
        private string UserName;


        public MainWindow()
        {
            InitializeComponent();
            Dock.IsEnabled = false;
            Dialog = new OpenFileDialog()
            {
                Filter = "All files (*.*)|*.*",
                FilterIndex = 0,
            };
            serverEndPoint = new IPEndPoint(IPAddress.Parse(serverIP), serverPort);
        }

        private async void Listen()
        {
            while (isListening)
            {
                var result = await client.ReceiveAsync();
                string message = Encoding.UTF8.GetString(result.Buffer);

                historyList.Items.Add(message);
            }
        }
        private async void SendMessage(string message)
        {
            byte[] data = Encoding.UTF8.GetBytes(message);
            await client.SendAsync(data, data.Length, serverEndPoint);
        }
        private void AddAttachmentClick(object sender, RoutedEventArgs e)
        {
            Dialog.FileName = string.Empty; 
            if (Dialog.ShowDialog() == true)
            {
                msgTextBox.Text += Dialog.FileName;
            }
        }
        private void JoinMenuItemClick(object sender, RoutedEventArgs e)
        {
            Login lw = new Login();
            lw.ShowDialog();
            UserName = lw.LoginTxtBox.Text;

            SendMessage("<join>");

            if (!isListening)
            {
                Dock.IsEnabled = true;
                isListening = true;
                Listen();
            }
        }

        private void LeaveMenuItemClick(object sender, RoutedEventArgs e)
        {
            SendMessage("<leave>");
            Dock.IsEnabled = false;
            isListening = false;
        }

        private void SendBtnClick(object sender, RoutedEventArgs e)
        {
            string message = $">>{UserName}:\n{msgTextBox.Text}\t \n\t\t\t{DateTime.Now.ToString("hh:mm tt")}"; 
            SendMessage(message);
            msgTextBox.Text = "";
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            SendMessage("<leave>");
            isListening = false;
        }
    }
}

