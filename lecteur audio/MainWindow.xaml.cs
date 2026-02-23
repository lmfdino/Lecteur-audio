using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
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
using System.Windows.Threading;

namespace lecteur_audio
{
    /// <summary>
    /// Logique d'interaction pour MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MediaPlayer player = new MediaPlayer();

        public MainWindow()
        {
            InitializeComponent();
        
            DispatcherTimer timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Update;
            timer.Start();
        }

        private void Update(object sender, EventArgs e)
        {
           if(player.Source != null && player.NaturalDuration.HasTimeSpan)
            {
                prog.Minimum = 0;
                prog.Maximum = player.NaturalDuration.TimeSpan.TotalSeconds;
                    prog.Value = player.Position.TotalSeconds;
            }
        }

        private void OpenFile_Click(object sender, RoutedEventArgs e)
        {

             OpenFileDialog fileDialog = new OpenFileDialog();
            fileDialog.Filter = "MP3 files (*.mp3)|*.mp3|All files(*.*)|*.*";
            if(fileDialog.ShowDialog() == true )
            {
                player.Open(new System.Uri(fileDialog.FileName));
                player.Play();
                FilePath.Text = fileDialog.FileName;
            }

        }

   
        private void Jouer_Click(object sender, RoutedEventArgs e)
        {
            player.Play();
        }

        private void Pause_Click(object sender, RoutedEventArgs e)
        {
            player.Pause();
        }

        private void Stop_Click(object sender, RoutedEventArgs e)
        {
            player.Stop();

        }

        private void volume_change(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            player.Volume = vol.Value / 100;
        }
    }
}
