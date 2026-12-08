using Dapper;
using Examen1.Models;
using Microsoft.Data.Sqlite;

namespace Examen1.Data
{
    public class ResumenCaja
    {
        public int BonchesValidos { get; set; }
        public int BonchesRechazados { get; set; }
        public int LimiteBonches { get; set; }
        public int TotalTallos { get; set; }
        public int VariedadesDistintas { get; set; }
    }

    public class FloriculturaDb
    {
        private readonly SqliteConnection _conexion;

        public FloriculturaDb(string nombreBdd = "floricultura.db")
        {
            string rutaBdd = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                nombreBdd);

            _conexion = new SqliteConnection($"Data Source={rutaBdd}");
            _conexion.Open();
            _conexion.Execute("PRAGMA foreign_keys = ON;");

            CrearTablas();
            InicializarVariedades();
        }

        private void CrearTablas()
        {
            _conexion.Execute(@"CREATE TABLE IF NOT EXISTS Variedad (
                                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                    Nombre TEXT NOT NULL,
                                    Color TEXT NOT NULL,
                                    LongitudMinCm REAL NOT NULL,
                                    LongitudMaxCm REAL NOT NULL
                                );");

            _conexion.Execute(@"CREATE TABLE IF NOT EXISTS Caja (
                                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                    Cliente TEXT NOT NULL,
                                    TipoCaja TEXT NOT NULL,
                                    CodigoEtiqueta TEXT NOT NULL,
                                    Estado TEXT NOT NULL,
                                    FechaCierre TEXT NOT NULL,
                                    MotivoReapertura TEXT NOT NULL DEFAULT ''
                                );");

            _conexion.Execute(@"CREATE TABLE IF NOT EXISTS Bonche (
                                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                    CajaId INTEGER NOT NULL,
                                    VariedadId INTEGER NOT NULL,
                                    Bloque TEXT NOT NULL,
                                    Cosechador TEXT NOT NULL,
                                    Tallos INTEGER NOT NULL,
                                    LongitudCm REAL NOT NULL,
                                    Rechazado INTEGER NOT NULL,
                                    CausaRechazo TEXT NOT NULL,
                                    FOREIGN KEY (CajaId) REFERENCES Caja(Id) ON DELETE CASCADE,
                                    FOREIGN KEY (VariedadId) REFERENCES Variedad(Id)
                                );");
        }

        private void InicializarVariedades()
        {
            int total = _conexion.ExecuteScalar<int>("SELECT COUNT(*) FROM Variedad;");
            if (total > 0)
                return;

            List<Variedad> iniciales = new()
            {
                new Variedad { Nombre = "Rosa Roja", Color = "Rojo", LongitudMinCm = 40, LongitudMaxCm = 90 },
                new Variedad { Nombre = "Rosa Blanca", Color = "Blanco", LongitudMinCm = 40, LongitudMaxCm = 80 },
                new Variedad { Nombre = "Rosa Vino", Color = "Vino", LongitudMinCm = 50, LongitudMaxCm = 90 },
                new Variedad { Nombre = "Rosa Rosada", Color = "Rosado", LongitudMinCm = 40, LongitudMaxCm = 85 },
                new Variedad { Nombre = "Rosa Amarilla", Color = "Amarillo", LongitudMinCm = 40, LongitudMaxCm = 75 }
            };

            foreach (Variedad v in iniciales)
                InsertarVariedad(v);
        }

        public static int CalcularTallos(double longitudCm)
        {
            return longitudCm >= 80 ? 20 : 25;
        }

        public static int ObtenerLimiteBonches(string tipoCaja)
        {
            return string.Equals(tipoCaja, "HB", StringComparison.OrdinalIgnoreCase) ? 8 : 4;
        }

        public Variedad InsertarVariedad(Variedad variedad)
        {
            string sql = @"INSERT INTO Variedad (Nombre, Color, LongitudMinCm, LongitudMaxCm)
                           VALUES (@Nombre, @Color, @LongitudMinCm, @LongitudMaxCm);
                           SELECT last_insert_rowid();";
            variedad.Id = _conexion.ExecuteScalar<int>(sql, variedad);
            return variedad;
        }

        public List<Variedad> ObtenerVariedades()
        {
            return _conexion.Query<Variedad>("SELECT * FROM Variedad ORDER BY Nombre;").AsList();
        }

        public Variedad? ObtenerVariedadPorId(int id)
        {
            return _conexion.QueryFirstOrDefault<Variedad>("SELECT * FROM Variedad WHERE Id = @Id;", new { Id = id });
        }

        public Caja InsertarCaja(Caja caja)
        {
            caja.Estado = "Armando";
            caja.FechaCierre = string.Empty;
            caja.MotivoReapertura = string.Empty;

            string sql = @"INSERT INTO Caja (Cliente, TipoCaja, CodigoEtiqueta, Estado, FechaCierre, MotivoReapertura)
                           VALUES (@Cliente, @TipoCaja, @CodigoEtiqueta, @Estado, @FechaCierre, @MotivoReapertura);
                           SELECT last_insert_rowid();";
            caja.Id = _conexion.ExecuteScalar<int>(sql, caja);
            return caja;
        }

        public List<Caja> ObtenerCajas()
        {
            return _conexion.Query<Caja>("SELECT * FROM Caja ORDER BY Id DESC;").AsList();
        }

        public Caja? ObtenerCajaPorId(int id)
        {
            return _conexion.QueryFirstOrDefault<Caja>("SELECT * FROM Caja WHERE Id = @Id;", new { Id = id });
        }

        public (bool Ok, string Mensaje) ActualizarCaja(Caja caja)
        {
            Caja? actual = ObtenerCajaPorId(caja.Id);
            if (actual is null)
                return (false, "No se encontró la caja.");

            if (actual.Estado == "Cerrada")
                return (false, "La caja está cerrada y no puede editarse. Debe reabrirla primero indicando el motivo.");

            int nuevoLimite = ObtenerLimiteBonches(caja.TipoCaja);
            int bonchesValidos = ContarBonchesValidos(caja.Id);
            if (bonchesValidos > nuevoLimite)
                return (false, $"No se puede cambiar a {caja.TipoCaja} porque ya tiene {bonchesValidos} bonches válidos (máximo {nuevoLimite}).");

            string sql = @"UPDATE Caja
                           SET Cliente = @Cliente,
                               TipoCaja = @TipoCaja,
                               CodigoEtiqueta = @CodigoEtiqueta
                           WHERE Id = @Id;";
            _conexion.Execute(sql, caja);
            return (true, "Caja actualizada.");
        }

        public (bool Ok, string Mensaje) EliminarCaja(int cajaId)
        {
            Caja? actual = ObtenerCajaPorId(cajaId);
            if (actual is null)
                return (false, "No se encontró la caja.");

            if (actual.Estado == "Cerrada")
                return (false, "No se puede eliminar una caja cerrada. Reábrala primero indicando el motivo.");

            _conexion.Execute("DELETE FROM Caja WHERE Id = @Id;", new { Id = cajaId });
            return (true, "Caja eliminada.");
        }

        public (bool Ok, string Mensaje) CerrarCaja(int cajaId)
        {
            Caja? caja = ObtenerCajaPorId(cajaId);
            if (caja is null)
                return (false, "No se encontró la caja.");

            if (caja.Estado == "Cerrada")
                return (false, "La caja ya está cerrada.");

            List<Bonche> bonches = ObtenerBonchesPorCaja(cajaId);
            if (bonches.Count == 0)
                return (false, "No se permite cerrar una caja vacía.");

            int validos = bonches.Count(b => !b.Rechazado);
            if (validos == 0)
                return (false, "No se permite cerrar una caja que contenga únicamente bonches rechazados.");

            string fecha = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
            _conexion.Execute(
                "UPDATE Caja SET Estado = 'Cerrada', FechaCierre = @Fecha WHERE Id = @Id;",
                new { Fecha = fecha, Id = cajaId });

            return (true, "Caja cerrada correctamente.");
        }

        public (bool Ok, string Mensaje) ReabrirCaja(int cajaId, string motivo)
        {
            Caja? caja = ObtenerCajaPorId(cajaId);
            if (caja is null)
                return (false, "No se encontró la caja.");

            if (caja.Estado != "Cerrada")
                return (false, "La caja ya está abierta.");

            if (string.IsNullOrWhiteSpace(motivo))
                return (false, "Debe indicar obligatoriamente el motivo para reabrir la caja.");

            _conexion.Execute(
                "UPDATE Caja SET Estado = 'Armando', FechaCierre = '', MotivoReapertura = @Motivo WHERE Id = @Id;",
                new { Motivo = motivo.Trim(), Id = cajaId });

            return (true, "Caja reabierta correctamente.");
        }

        private int ContarBonchesValidos(int cajaId, int excluirBoncheId = 0)
        {
            return _conexion.ExecuteScalar<int>(
                "SELECT COUNT(*) FROM Bonche WHERE CajaId = @CajaId AND Rechazado = 0 AND Id <> @ExcluirId;",
                new { CajaId = cajaId, ExcluirId = excluirBoncheId });
        }

        private (bool Ok, string Mensaje) ValidarBonche(Bonche bonche, bool esEdicion)
        {
            Caja? caja = ObtenerCajaPorId(bonche.CajaId);
            if (caja is null)
                return (false, "La caja seleccionada no existe.");

            if (caja.Estado == "Cerrada")
                return (false, "Una caja cerrada no puede editarse. Reábrala primero indicando el motivo.");

            Variedad? variedad = ObtenerVariedadPorId(bonche.VariedadId);
            if (variedad is null)
                return (false, "Debe seleccionar una variedad válida.");

            if (string.IsNullOrWhiteSpace(bonche.Bloque) || string.IsNullOrWhiteSpace(bonche.Cosechador))
                return (false, "Complete el bloque y el nombre del cosechador.");

            if (bonche.LongitudCm < variedad.LongitudMinCm || bonche.LongitudCm > variedad.LongitudMaxCm)
                return (false, $"La longitud para {variedad.Nombre} debe estar entre {variedad.LongitudMinCm} cm y {variedad.LongitudMaxCm} cm.");

            if (bonche.Rechazado && string.IsNullOrWhiteSpace(bonche.CausaRechazo))
                return (false, "Debe ingresar la causa del rechazo.");

            if (!bonche.Rechazado)
            {
                int limite = ObtenerLimiteBonches(caja.TipoCaja);
                int actuales = ContarBonchesValidos(caja.Id, esEdicion ? bonche.Id : 0);
                if (actuales >= limite)
                    return (false, $"La caja {caja.TipoCaja} admite máximo {limite} bonches aprobados.");
            }

            return (true, string.Empty);
        }

        public (bool Ok, string Mensaje) InsertarBonche(Bonche bonche)
        {
            (bool ok, string msg) = ValidarBonche(bonche, false);
            if (!ok)
                return (false, msg);

            bonche.Tallos = CalcularTallos(bonche.LongitudCm);
            if (!bonche.Rechazado)
                bonche.CausaRechazo = string.Empty;

            string sql = @"INSERT INTO Bonche (CajaId, VariedadId, Bloque, Cosechador, Tallos, LongitudCm, Rechazado, CausaRechazo)
                           VALUES (@CajaId, @VariedadId, @Bloque, @Cosechador, @Tallos, @LongitudCm, @Rechazado, @CausaRechazo);
                           SELECT last_insert_rowid();";
            bonche.Id = _conexion.ExecuteScalar<int>(sql, bonche);
            return (true, "Bonche registrado correctamente.");
        }

        public (bool Ok, string Mensaje) ActualizarBonche(Bonche bonche)
        {
            (bool ok, string msg) = ValidarBonche(bonche, true);
            if (!ok)
                return (false, msg);

            bonche.Tallos = CalcularTallos(bonche.LongitudCm);
            if (!bonche.Rechazado)
                bonche.CausaRechazo = string.Empty;

            string sql = @"UPDATE Bonche
                           SET VariedadId = @VariedadId,
                               Bloque = @Bloque,
                               Cosechador = @Cosechador,
                               Tallos = @Tallos,
                               LongitudCm = @LongitudCm,
                               Rechazado = @Rechazado,
                               CausaRechazo = @CausaRechazo
                           WHERE Id = @Id;";
            int filas = _conexion.Execute(sql, bonche);
            return filas > 0 ? (true, "Bonche actualizado.") : (false, "No se encontró el bonche.");
        }

        public (bool Ok, string Mensaje) EliminarBonche(int boncheId, int cajaId)
        {
            Caja? caja = ObtenerCajaPorId(cajaId);
            if (caja is null)
                return (false, "No se encontró la caja.");

            if (caja.Estado == "Cerrada")
                return (false, "Una caja cerrada no puede editarse. Reábrala primero indicando el motivo.");

            int filas = _conexion.Execute("DELETE FROM Bonche WHERE Id = @Id;", new { Id = boncheId });
            return filas > 0 ? (true, "Bonche eliminado.") : (false, "No se encontró el bonche.");
        }

        public List<Bonche> ObtenerBonchesPorCaja(int cajaId)
        {
            string sql = @"SELECT b.*, v.Nombre AS VariedadNombre
                           FROM Bonche b
                           LEFT JOIN Variedad v ON v.Id = b.VariedadId
                           WHERE b.CajaId = @CajaId
                           ORDER BY b.Id;";
            return _conexion.Query<Bonche>(sql, new { CajaId = cajaId }).AsList();
        }

        public ResumenCaja ObtenerResumenCaja(int cajaId)
        {
            Caja? caja = ObtenerCajaPorId(cajaId);
            List<Bonche> bonches = ObtenerBonchesPorCaja(cajaId);
            List<Bonche> validos = bonches.Where(b => !b.Rechazado).ToList();

            return new ResumenCaja
            {
                BonchesValidos = validos.Count,
                BonchesRechazados = bonches.Count(b => b.Rechazado),
                LimiteBonches = caja is not null ? ObtenerLimiteBonches(caja.TipoCaja) : 4,
                TotalTallos = validos.Sum(b => b.Tallos),
                VariedadesDistintas = validos.Select(b => b.VariedadId).Distinct().Count()
            };
        }

        public List<Bonche> ObtenerRechazos()
        {
            string sql = @"SELECT b.*, v.Nombre AS VariedadNombre, c.CodigoEtiqueta AS CodigoCaja, c.Cliente AS ClienteCaja
                           FROM Bonche b
                           INNER JOIN Variedad v ON v.Id = b.VariedadId
                           INNER JOIN Caja c ON c.Id = b.CajaId
                           WHERE b.Rechazado = 1
                           ORDER BY b.Id DESC;";
            return _conexion.Query<Bonche>(sql).AsList();
        }
    }
}
