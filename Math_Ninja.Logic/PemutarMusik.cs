using System;
using NAudio.Wave;
namespace MathNinja.Logika
{
    public class PemutarMusik : IDisposable
    {
        private AudioFileReader? _audio;
        private WaveOutEvent? _output;
        private bool _sedangBerhenti;
        public void Putar(string lokasiFile)
        {
            Hentikan();
            _sedangBerhenti = false;

            _audio = new AudioFileReader(lokasiFile);
            _output = new WaveOutEvent();
            _output.PlaybackStopped += SaatMusikSelesai;
            _output.Init(_audio);
            _output.Play();
        }

        private void SaatMusikSelesai(object? sender, StoppedEventArgs e)
        {
            if (_sedangBerhenti || _audio == null || _output == null)
                return;

            if (e.Exception != null)
                return;

            _audio.Position = 0;
            _output.Play();
        }

        public void Hentikan()
        {
            _sedangBerhenti = true;
            
            if (_output != null)
            {
                _output.PlaybackStopped -= SaatMusikSelesai;
                _output.Stop();
                _output.Dispose();
                _output = null;
            }

            _audio?.Dispose();
            _audio = null;
        }

        public void Dispose()
        {
            Hentikan();
        }
    }
}
