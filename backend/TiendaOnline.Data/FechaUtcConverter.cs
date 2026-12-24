using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace TiendaOnline.Data;

public class FechaUtcConverter() : ValueConverter<DateTime, DateTime>(
    fecha => fecha,
    fecha => DateTime.SpecifyKind(fecha, DateTimeKind.Utc));
