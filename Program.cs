using QRCoder;

var builder = WebApplication.CreateBuilder(args);

// Habilitar CORS por si lo llamas desde una web app en el futuro
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();
app.UseCors("AllowAll");

// ---------------------------------------------------------
// ENDPOINT 1: Utilidad para codificar texto (Lo que pediste)
// Uso: GET /api/encode?text=Hola Mundo
// ---------------------------------------------------------
app.MapGet("/api/encode", (string text) =>
{
    if (string.IsNullOrEmpty(text)) return Results.BadRequest("El texto es requerido");

    // Esto convierte "Hola Mundo" en "Hola%20Mundo"
    var encodedText = Uri.EscapeDataString(text);

    return Results.Ok(encodedText);
});

// ---------------------------------------------------------
// ENDPOINT 2: Generador de QR (El que usará Crystal)
// Uso: GET /api/qr?text=TextoDeFactura&size=20
// ---------------------------------------------------------
app.MapGet("/api/qr", (string text, int? size) =>
{
    if (string.IsNullOrEmpty(text)) return Results.BadRequest("El texto es requerido");

    // Validar tamaño (pixels por módulo)
    int pixelSize = size ?? 5; // Valor por defecto

    using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
    {
        // Crear datos del QR
        QRCodeData qrCodeData = qrGenerator.CreateQrCode(text, QRCodeGenerator.ECCLevel.Q);

        // Renderizar a bytes PNG (Ligero y rápido, no requiere System.Drawing)
        PngByteQRCode qrCode = new PngByteQRCode(qrCodeData);
        byte[] qrCodeBytes = qrCode.GetGraphic(pixelSize);

        // Devolver la imagen directamente
        return Results.File(qrCodeBytes, "image/png");
    }
});

app.Run();