using NAudio;
using NAudio.Wave;

namespace bingo_musical;

public partial class Form1 : Form
{
    private string[] archivos = Array.Empty<string>();
    private readonly Queue<string> pendientes = new();
    private WaveOut? reproductor;
    private AudioFileReader? lector;
    private TimeSpan inicioReproduccion;
    private bool arrastrandoBarra;

    public Form1()
    {
        InitializeComponent();

        btnCarpeta.Click += (_, _) => ElegirCarpeta();
        btnSacar.Click += (_, _) => SacarCancion();
        btnReiniciar.Click += (_, _) => ReiniciarRonda();
        btnPausa.Click += (_, _) => AlternarReproduccion();
        barraProgreso.MouseDown += (_, e) => arrastrandoBarra = e.Button == MouseButtons.Left;
        barraProgreso.MouseUp += (_, _) => TerminarArrastre();
        barraProgreso.MouseCaptureChanged += (_, _) => TerminarArrastre();
        barraProgreso.Scroll += (_, _) => MoverBarra();
        relojProgreso.Tick += (_, _) => ActualizarProgreso();
        FormClosed += (_, _) => DetenerAudio();

        ActualizarControles();
        ActualizarReproductor();
    }

    private void ElegirCarpeta()
    {
        using var dialogo = new FolderBrowserDialog();

        if (dialogo.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            archivos = Directory.GetFiles(dialogo.SelectedPath, "*.mp3");
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, error.Message, "No se pudo leer la carpeta");
            return;
        }

        ReiniciarRonda();

        if (archivos.Length == 0)
            lblActual.Text = "La carpeta no contiene archivos MP3.";
    }

    private void ReiniciarRonda()
    {
        DetenerAudio();
        Random.Shared.Shuffle(archivos);

        pendientes.Clear();
        foreach (string archivo in archivos)
        {
            pendientes.Enqueue(archivo);
        }

        lstHistorial.Items.Clear();
        lblActual.Text = "Sin canción seleccionada";
        ActualizarControles();
    }

    private void SacarCancion()
    {
        if (!pendientes.TryDequeue(out var ruta))
            return;

        string titulo = Path.GetFileNameWithoutExtension(ruta);
        DetenerAudio();
        ActualizarControles();

        try
        {
            lector = new AudioFileReader(ruta);
            Reproducir(lector, TimeSpan.Zero);
        }
        catch (Exception error)
        {
            MostrarErrorAudio(error, $"No se pudo reproducir {titulo}");
            return;
        }

        lblActual.Text = titulo;
        lstHistorial.Items.Add(titulo);
        lstHistorial.TopIndex = lstHistorial.Items.Count - 1;
        ActualizarReproductor();
    }

    private void DetenerAudio()
    {
        relojProgreso.Stop();
        SoltarSalida();
        lector?.Dispose();
        lector = null;
        inicioReproduccion = TimeSpan.Zero;
        arrastrandoBarra = false;
        ActualizarReproductor();
    }

    private void SoltarSalida()
    {
        WaveOut? salida = reproductor;
        reproductor = null;
        if (salida is not null)
        {
            salida.PlaybackStopped -= AlTerminarReproduccion;
            salida.Dispose();
        }
    }

    private void Reproducir(AudioFileReader pista, TimeSpan posicion)
    {
        pista.CurrentTime = posicion;
        inicioReproduccion = pista.CurrentTime;
        reproductor = new WaveOut();
        reproductor.PlaybackStopped += AlTerminarReproduccion;
        reproductor.Init(pista);
        reproductor.Play();
    }

    private void AlternarReproduccion()
    {
        if (lector is not { } pista)
            return;

        try
        {
            switch (reproductor?.PlaybackState)
            {
                case PlaybackState.Playing:
                    reproductor.Pause();
                    break;
                case PlaybackState.Paused:
                    reproductor.Play();
                    break;
                default:
                    bool volverAlInicio = reproductor is not null || inicioReproduccion >= pista.TotalTime;
                    SoltarSalida();
                    Reproducir(pista, volverAlInicio ? TimeSpan.Zero : inicioReproduccion);
                    break;
            }

            ActualizarReproductor();
        }
        catch (Exception error)
        {
            MostrarErrorAudio(error, "No se pudo cambiar la reproducción");
        }
    }

    private void AlTerminarReproduccion(object? sender, StoppedEventArgs e)
    {
        // WaveOut publica el evento en el contexto de WinForms desde el que se creó.
        if (!ReferenceEquals(sender, reproductor) || lector is not { } pista)
            return;

        if (e.Exception is { } error)
        {
            MostrarErrorAudio(error, "Se interrumpió la reproducción");
            return;
        }

        SoltarSalida();
        inicioReproduccion = pista.TotalTime;
        ActualizarReproductor();
    }

    private void MoverBarra()
    {
        if (lector is not { } pista)
            return;

        TimeSpan posicion = pista.TotalTime * ((double)barraProgreso.Value / barraProgreso.Maximum);
        if (arrastrandoBarra)
        {
            MostrarTiempo(posicion, pista.TotalTime);
            return;
        }

        try
        {
            bool estabaSonando = reproductor?.PlaybackState == PlaybackState.Playing;
            // Al cerrar la salida también se descarta el audio pendiente de la posición anterior.
            SoltarSalida();
            inicioReproduccion = posicion;
            if (estabaSonando && posicion < pista.TotalTime)
                Reproducir(pista, posicion);

            ActualizarReproductor();
        }
        catch (Exception error)
        {
            MostrarErrorAudio(error, "No se pudo cambiar la posición");
        }
    }

    private void TerminarArrastre()
    {
        if (!arrastrandoBarra)
            return;

        arrastrandoBarra = false;
        MoverBarra();
    }

    private void ActualizarReproductor()
    {
        TimeSpan duracion = lector?.TotalTime ?? TimeSpan.Zero;
        PlaybackState? estado = reproductor?.PlaybackState;
        btnPausa.Enabled = lector is not null;
        barraProgreso.Enabled = duracion > TimeSpan.Zero;
        btnPausa.Text = estado switch
        {
            PlaybackState.Playing => "Pausar",
            _ when lector is null => "Reproducir",
            _ when inicioReproduccion >= duracion => "Volver a reproducir",
            _ => "Reanudar"
        };

        relojProgreso.Enabled = estado == PlaybackState.Playing;
        ActualizarProgreso();
    }

    private void ActualizarProgreso()
    {
        if (arrastrandoBarra)
            return;

        TimeSpan duracion = lector?.TotalTime ?? TimeSpan.Zero;
        TimeSpan posicion = inicioReproduccion;
        if (reproductor is { } salida && lector is { } pista)
        {
            try
            {
                posicion += TimeSpan.FromSeconds((double)salida.GetPosition() / pista.WaveFormat.AverageBytesPerSecond);
            }
            catch (MmException error)
            {
                MostrarErrorAudio(error, "Se perdió la salida de audio");
                return;
            }
        }

        posicion = posicion > duracion ? duracion : posicion;
        barraProgreso.Value = duracion > TimeSpan.Zero
            ? (int)Math.Round(posicion / duracion * barraProgreso.Maximum)
            : 0;
        MostrarTiempo(posicion, duracion);
    }

    private void MostrarTiempo(TimeSpan posicion, TimeSpan duracion)
    {
        lblTiempo.Text = $"{FormatearTiempo(posicion)} / {FormatearTiempo(duracion)}";
    }

    private static string FormatearTiempo(TimeSpan tiempo)
    {
        return $"{(int)tiempo.TotalMinutes}:{tiempo.Seconds:00}";
    }

    private void MostrarErrorAudio(Exception error, string titulo)
    {
        DetenerAudio();
        lblActual.Text = "Sin canción seleccionada";
        MessageBox.Show(this, error.Message, titulo, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private void ActualizarControles()
    {
        btnSacar.Enabled = pendientes.Count > 0;
        btnReiniciar.Enabled = archivos.Length > 0;
        lblPendientes.Text = $"Pendientes: {pendientes.Count}";
    }
}
