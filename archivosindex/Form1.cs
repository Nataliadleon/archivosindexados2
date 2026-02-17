using System.Collections.Generic;
using System.Linq;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace archivosindex
{
    public partial class Form1 : Form
    {
        private const int TAMANO_REGISTRO = 128;
        private SortedDictionary<int, long> indice = new SortedDictionary<int, long>();
        //private SortedDictionary<int, long> indiceEnMemoria = new SortedDictionary<int, long>();
        private SortedDictionary<int, long> indiceEnMemoria = new SortedDictionary<int, long>();
        private string rutaActualDatos = "";
        public Form1()
        {
            InitializeComponent();
        }
        private void CrearArchivoIndexado()
        {
            try
            {
                // 1. Configurar dónde guardar el archivo de datos
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Archivo de Datos (*.dat)|*.dat";
                sfd.Title = "Crear Nuevo Archivo Indexado";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    string rutaDatos = sfd.FileName;
                    // Creamos la ruta del índice cambiando .dat por .idx
                    string rutaIndice = Path.ChangeExtension(rutaDatos, ".idx");

                    // Limpiamos el índice en memoria antes de empezar
                    indice.Clear();

                    // 2. Abrir los flujos de escritura
                    using (FileStream fsDatos = new FileStream(rutaDatos, FileMode.Create))
                    using (BinaryWriter writerDatos = new BinaryWriter(fsDatos))
                    {
                        long posicionActual = 0;

                        foreach (DataGridViewRow fila in dgvDatos.Rows)
                        {
                            if (fila.IsNewRow) continue;

                            // Extraer ID y Contenido de la tabla
                            if (int.TryParse(fila.Cells[0].Value?.ToString(), out int id))
                            {
                                string contenido = fila.Cells[1].Value?.ToString() ?? "";

                                // A. Preparar el registro de tamaño fijo (128 bytes)
                                byte[] buffer = new byte[TAMANO_REGISTRO];
                                byte[] bytesTexto = Encoding.UTF8.GetBytes(contenido);
                                // Copiamos el texto al buffer, asegurando que no exceda los 128 bytes
                                Array.Copy(bytesTexto, buffer, Math.Min(bytesTexto.Length, TAMANO_REGISTRO));

                                // B. Escribir en el archivo de DATOS
                                writerDatos.Write(buffer);

                                // C. AGREGAR AL ÍNDICE: Guardamos el ID y en qué byte comienza
                                // El índice no se escribe en el .dat, se guarda en memoria primero
                                indice.Add(id, posicionActual);

                                // D. Actualizar el puntero para el siguiente registro
                                posicionActual += TAMANO_REGISTRO;
                            }
                        }
                    }

                    // 3. Ahora guardamos el índice físico (.idx) basado en lo que recolectamos
                    GuardarArchivoIndiceFisico(rutaIndice);

                    MessageBox.Show($"¡Éxito!\nSe han creado dos archivos:\n1. Datos (.dat)\n2. Índice (.idx)",
                                    "Proceso Completado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    dgvDatos.Rows.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al crear archivos indexados: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




        private void CopiarArchivoIndexado()
        {
            try
            {
                // 1. Seleccionar el archivo .dat original
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "Archivo de Datos (*.dat)|*.dat";
                ofd.Title = "Seleccionar archivo indexado para copiar";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string rutaOrigenDat = ofd.FileName;
                    string rutaOrigenIdx = Path.ChangeExtension(rutaOrigenDat, ".idx");

                    // Verificar que el índice existe antes de copiar
                    if (!File.Exists(rutaOrigenIdx))
                    {
                        MessageBox.Show("No se encontró el archivo de índice (.idx). La copia no será funcional.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    // 2. Seleccionar carpeta de destino
                    FolderBrowserDialog fbd = new FolderBrowserDialog();
                    fbd.Description = "Seleccione la carpeta de destino para la copia";

                    if (fbd.ShowDialog() == DialogResult.OK)
                    {
                        string carpetaDestino = fbd.SelectedPath;
                        string nombreBase = Path.GetFileName(rutaOrigenDat);
                        string nombreIndice = Path.GetFileName(rutaOrigenIdx);

                        string rutaDestinoDat = Path.Combine(carpetaDestino, "Copia_" + nombreBase);
                        string rutaDestinoIdx = Path.Combine(carpetaDestino, "Copia_" + nombreIndice);

                        // 3. Ejecutar la copia de ambos archivos
                        File.Copy(rutaOrigenDat, rutaDestinoDat, true);

                        if (File.Exists(rutaOrigenIdx))
                        {
                            File.Copy(rutaOrigenIdx, rutaDestinoIdx, true);
                        }

                        MessageBox.Show($"¡Copia exitosa!\nSe han copiado los archivos de datos e índice a:\n{carpetaDestino}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al copiar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void EliminarArchivoIndexado()
        {
            try
            {
                // 1. Seleccionar el archivo .dat que se desea eliminar
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "Archivo de Datos (*.dat)|*.dat";
                ofd.Title = "Seleccionar archivo indexado para eliminar";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string rutaDatos = ofd.FileName;
                    string rutaIndice = Path.ChangeExtension(rutaDatos, ".idx");

                    // 2. Confirmación doble (porque eliminaremos dos archivos)
                    DialogResult resultado = MessageBox.Show(
                        $"¿Está seguro de eliminar este archivo y su índice?\n\nArchivo: {Path.GetFileName(rutaDatos)}\nÍndice: {Path.GetFileName(rutaIndice)}",
                        "Confirmar eliminación permanente",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (resultado == DialogResult.Yes)
                    {
                        // 3. Eliminar archivo de datos
                        if (File.Exists(rutaDatos)) File.Delete(rutaDatos);

                        // 4. Eliminar archivo de índice
                        if (File.Exists(rutaIndice)) File.Delete(rutaIndice);

                        // 5. Limpiar la interfaz y el índice en memoria si el archivo borrado era el actual
                        if (rutaDatos == rutaActualDatos)
                        {
                            dgvDatos.Rows.Clear();
                            indiceEnMemoria.Clear();
                            rutaActualDatos = "";
                        }

                        MessageBox.Show("Ambos archivos han sido eliminados correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (IOException)
            {
                MessageBox.Show("No se pueden eliminar los archivos porque están siendo usados por el programa u otro proceso.", "Error de acceso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // Método auxiliar para escribir el archivo .idx
        private void GuardarArchivoIndiceFisico(string ruta)
        {
            using (FileStream fsIndice = new FileStream(ruta, FileMode.Create))
            using (BinaryWriter writerIndice = new BinaryWriter(fsIndice))
            {
                foreach (var par in indice)
                {
                    writerIndice.Write(par.Key);   // Guardamos la Llave (4 bytes por ser int)
                    writerIndice.Write(par.Value); // Guardamos la Posición (8 bytes por ser long)
                }
            }
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            ConfigurarDataGridViews();
        }
        private void ConfigurarDataGridViews()
        {
            dgvDatos.Columns.Clear();
            dgvDatos.Columns.Add("ID", "ID (Llave)");
            dgvDatos.Columns.Add("Contenido", "Datos del Registro");
            dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvPropiedades.Columns.Clear();
            dgvPropiedades.Columns.Add("Propiedad", "Propiedad");
            dgvPropiedades.Columns.Add("Valor", "Valor");
            dgvPropiedades.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void CargarArchivoIndexado()
        {
            try
            {
                // 1. Seleccionar el archivo de datos (.dat)
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "Archivo de Datos (*.dat)|*.dat";
                ofd.Title = "Abrir Archivo Indexado";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string rutaDatos = ofd.FileName;
                    string rutaIndice = Path.ChangeExtension(rutaDatos, ".idx");

                    // 2. Verificar si existe el archivo de índice correspondiente
                    if (!File.Exists(rutaIndice))
                    {
                        MessageBox.Show("No se encontró el archivo de índice (.idx) asociado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // 3. Limpiar todo antes de cargar
                    dgvDatos.Rows.Clear();
                    indiceEnMemoria.Clear();

                    // 4. PASO A: Reconstruir el índice en memoria desde el archivo .idx
                    using (FileStream fsIdx = new FileStream(rutaIndice, FileMode.Open, FileAccess.Read))
                    using (BinaryReader readerIdx = new BinaryReader(fsIdx))
                    {
                        while (fsIdx.Position < fsIdx.Length)
                        {
                            int id = readerIdx.ReadInt32();      // Leer la llave
                            long posicion = readerIdx.ReadInt64(); // Leer el puntero (byte)
                            indiceEnMemoria.Add(id, posicion);
                        }
                    }

                    // 5. PASO B: Leer los datos reales desde el archivo .dat usando el índice
                    using (FileStream fsDat = new FileStream(rutaDatos, FileMode.Open, FileAccess.Read))
                    using (BinaryReader readerDat = new BinaryReader(fsDat))
                    {
                        foreach (var registro in indiceEnMemoria)
                        {
                            // Saltamos a la posición que nos indica el índice
                            fsDat.Seek(registro.Value, SeekOrigin.Begin);

                            byte[] buffer = readerDat.ReadBytes(TAMANO_REGISTRO);
                            string texto = Encoding.UTF8.GetString(buffer).TrimEnd('\0');

                            // Mostrar en el DataGridView: (ID, Texto)
                            dgvDatos.Rows.Add(registro.Key, texto);
                        }
                    }

                    MessageBox.Show("Archivo e índice cargados correctamente.", "Éxito");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void RenombrarArchivoIndexado()
        {
            try
            {
                // 1. Seleccionar el archivo de datos original
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "Archivo de Datos (*.dat)|*.dat";
                ofd.Title = "Seleccionar archivo para renombrar";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string rutaOrigenDat = ofd.FileName;
                    string rutaOrigenIdx = Path.ChangeExtension(rutaOrigenDat, ".idx");
                    string directorio = Path.GetDirectoryName(rutaOrigenDat);
                    string nombreSinExt = Path.GetFileNameWithoutExtension(rutaOrigenDat);

                    // 2. Pedir el nuevo nombre (Recuerda la referencia a Microsoft.VisualBasic)
                    string nuevoNombre = Microsoft.VisualBasic.Interaction.InputBox(
                        "Ingrese el nuevo nombre para el archivo (sin extensión):",
                        "Renombrar Archivo Indexado",
                        nombreSinExt);

                    if (!string.IsNullOrWhiteSpace(nuevoNombre))
                    {
                        // Construir las nuevas rutas
                        string nuevaRutaDat = Path.Combine(directorio, nuevoNombre + ".dat");
                        string nuevaRutaIdx = Path.Combine(directorio, nuevoNombre + ".idx");

                        // 3. Validar que el nuevo nombre no exista ya
                        if (File.Exists(nuevaRutaDat))
                        {
                            MessageBox.Show("Ya existe un archivo con ese nombre.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        // 4. Renombrar (Mover) ambos archivos
                        File.Move(rutaOrigenDat, nuevaRutaDat);

                        if (File.Exists(rutaOrigenIdx))
                        {
                            File.Move(rutaOrigenIdx, nuevaRutaIdx);
                        }

                        // 5. Actualizar la ruta global si el archivo renombrado es el que está abierto
                        if (rutaOrigenDat == rutaActualDatos)
                        {
                            rutaActualDatos = nuevaRutaDat;
                        }

                        MessageBox.Show("Archivos renombrados exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al renombrar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LimpiarSistemaIndexado()
        {
            // 1. Verificar si hay algo que limpiar
            if (dgvDatos.Rows.Count > 0 || indiceEnMemoria.Count > 0)
            {
                DialogResult resultado = MessageBox.Show(
                    "¿Desea limpiar la tabla y el índice en memoria?\n\nNota: Esto no borrará sus archivos físicos (.dat / .idx).",
                    "Limpiar Interfaz e Índice",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    // 2. Limpiar la parte VISUAL (DataGridView)
                    dgvDatos.Rows.Clear();
                    dgvPropiedades.Rows.Clear();

                    // 3. Limpiar la parte LÓGICA (Memoria RAM)
                    // Es vital para que el botón "Buscar" no encuentre fantasmas
                    indiceEnMemoria.Clear();

                    // 4. Resetear la ruta actual para evitar confusiones
                    rutaActualDatos = "";

                    MessageBox.Show("Memoria e interfaz limpias.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Ya se encuentra todo limpio.", "Aviso");
            }
        }
           private void VerPropiedadesIndexadas()
           {
            try
            {
                // 1. Seleccionar el archivo de datos
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "Archivo de Datos (*.dat)|*.dat";
                ofd.Title = "Ver Propiedades del Archivo Indexado";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string rutaDat = ofd.FileName;
                    string rutaIdx = Path.ChangeExtension(rutaDat, ".idx");

                    FileInfo infoDat = new FileInfo(rutaDat);
                    dgvPropiedades.Rows.Clear();

                    // 2. Propiedades del Archivo de DATOS
                    dgvPropiedades.Rows.Add("--- ARCHIVO DATOS ---", "");
                    dgvPropiedades.Rows.Add("Nombre DAT", infoDat.Name);
                    dgvPropiedades.Rows.Add("Tamaño DAT", infoDat.Length + " bytes");
                    dgvPropiedades.Rows.Add("Registros Totales", infoDat.Length / TAMANO_REGISTRO);
                    dgvPropiedades.Rows.Add("Ubicación", infoDat.DirectoryName);

                    // 3. Propiedades del Archivo de ÍNDICE
                    if (File.Exists(rutaIdx))
                    {
                        FileInfo infoIdx = new FileInfo(rutaIdx);
                        dgvPropiedades.Rows.Add("--- ARCHIVO ÍNDICE ---", "");
                        dgvPropiedades.Rows.Add("Nombre IDX", infoIdx.Name);
                        dgvPropiedades.Rows.Add("Tamaño IDX", infoIdx.Length + " bytes");
                        dgvPropiedades.Rows.Add("Última Sincronización", infoIdx.LastWriteTime.ToString());
                    }
                    else
                    {
                        dgvPropiedades.Rows.Add("--- ARCHIVO ÍNDICE ---", "¡NO ENCONTRADO!");
                    }

                    // 4. Metadatos Generales
                    dgvPropiedades.Rows.Add("--- ESTADO ---", "");
                    dgvPropiedades.Rows.Add("Fecha Creación", infoDat.CreationTime.ToString());
                    dgvPropiedades.Rows.Add("Atributos", infoDat.Attributes.ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al leer propiedades: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnGuardar_Click(object sender, EventArgs e)
        {
            CrearArchivoIndexado();
        }

        private void btnCargarIndice_Click(object sender, EventArgs e)
        {
            CargarArchivoIndexado();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            EliminarArchivoIndexado();
        }

        private void btnCopiar_Click(object sender, EventArgs e)
        {
            CopiarArchivoIndexado();
        }

        private void btnRenombrar_Click(object sender, EventArgs e)
        {
            RenombrarArchivoIndexado();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarSistemaIndexado();
        }

        private void btnVerPropiedades_Click(object sender, EventArgs e)
        {
           VerPropiedadesIndexadas();
        }
    }
}
