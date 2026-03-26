using Microsoft.AspNetCore.Mvc;
using MercadoPago.Client.Preference;
using MercadoPago.Client.Payment;
using MercadoPago.Resource.Preference;
using MercadoPago.Resource.Payment;
using System.Text.Json.Serialization;

namespace AReyes.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentsController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;

        public PaymentsController(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _configuration = configuration;
            _httpClient = httpClientFactory.CreateClient();
        }

        [HttpPost("create-preference")]
        public async Task<IActionResult> CreatePreference([FromBody] PaymentRequestDto body)
        {
            try
            {
                Console.WriteLine("🔍 BODY RECIBIDO:");
                Console.WriteLine($"Items count: {body.Items?.Count ?? 0}");

                if (body.Items != null && body.Items.Count > 0)
                {
                    foreach (var item in body.Items)
                    {
                        Console.WriteLine($"  - Title: {item.Title}");
                        Console.WriteLine($"  - Quantity: {item.Quantity}");
                        Console.WriteLine($"  - UnitPrice: {item.UnitPrice}");
                        Console.WriteLine($"  - CurrencyId: {item.CurrencyId}");
                    }
                }

                // Validar que hay items
                if (body.Items == null || body.Items.Count == 0)
                {
                    return BadRequest(new { error = "Items vacíos o nulos" });
                }

                // Crear items para Mercado Pago
                var items = new List<PreferenceItemRequest>();

                foreach (var item in body.Items)
                {
                    if (item.UnitPrice <= 0)
                    {
                        Console.WriteLine($"❌ unit_price inválido: {item.UnitPrice}");
                        return BadRequest(new { error = $"unit_price debe ser mayor a 0. Recibido: {item.UnitPrice}" });
                    }

                    items.Add(new PreferenceItemRequest
                    {
                        Title = item.Title ?? "Producto",
                        Quantity = item.Quantity > 0 ? item.Quantity : 1,
                        UnitPrice = item.UnitPrice,
                        CurrencyId = item.CurrencyId ?? "MXN"
                    });
                }

                // 🟢 OBTENER LA URL DE NGROK DESDE CONFIGURACIÓN
                var ngrokUrl = _configuration["NgrokUrl"] ?? "https://50ee-187-249-110-232.ngrok-free.app";

                // Crear preferencia CON WEBHOOK
                var preferenceRequest = new PreferenceRequest
                {
                    Items = items,
                    BackUrls = new PreferenceBackUrlsRequest
                    {
                        Success = body.BackUrls?.Success ?? "abarrotess://checkout/successPay",
                        Failure = body.BackUrls?.Failure ?? "abarrotess://checkout/paymentFailure",
                        Pending = body.BackUrls?.Pending ?? "abarrotess://checkout/pending"
                    },
                    AutoReturn = "approved",
                    ExternalReference = "ORDER-" + DateTime.Now.Ticks,
                    StatementDescriptor = "MI TIENDA",
                    BinaryMode = true,

                    // ⭐ AGREGAR WEBHOOK URL
                    NotificationUrl = $"{ngrokUrl}/api/payments/webhook",

                    // ⭐ AGREGAR METADATA DEL CLIENTE
                    Metadata = new Dictionary<string, object>
                    {
                        { "email", body.Metadata?.Email ?? "" },
                        { "nombre", body.Metadata?.Nombre ?? "" },
                        { "direccion", body.Metadata?.Direccion ?? "" }
                    },

                    Expires = false,
                    PaymentMethods = new PreferencePaymentMethodsRequest
                    {
                        DefaultInstallments = 1,
                        Installments = 1
                    }
                };

                Console.WriteLine("📤 ENVIANDO A MERCADO PAGO:");
                Console.WriteLine($"Items[0].UnitPrice: {preferenceRequest.Items[0].UnitPrice}");
                Console.WriteLine($"Webhook URL: {preferenceRequest.NotificationUrl}");

                var client = new PreferenceClient();
                Preference preference = await client.CreateAsync(preferenceRequest);

                Console.WriteLine("✅ Preferencia creada exitosamente");
                Console.WriteLine($"ID: {preference.Id}");

                return Ok(new
                {
                    id = preference.Id,
                    init_point = preference.InitPoint,
                    sandbox_init_point = preference.SandboxInitPoint
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"💥 ERROR: {ex.Message}");
                Console.WriteLine($"Stack: {ex.StackTrace}");
                return StatusCode(500, new { error = ex.Message });
            }
        }

        // ⭐⭐⭐ NUEVO ENDPOINT PARA WEBHOOK ⭐⭐⭐
        [HttpPost("webhook")]
        public async Task<IActionResult> WebhookMercadoPago([FromBody] WebhookNotification notification)
        {
            try
            {
                Console.WriteLine("🔔 ========================================");
                Console.WriteLine("🔔 WEBHOOK RECIBIDO DE MERCADO PAGO");
                Console.WriteLine("🔔 ========================================");
                Console.WriteLine($"📦 Tipo: {notification.Type}");
                Console.WriteLine($"📦 Action: {notification.Action}");
                Console.WriteLine($"📦 Data ID: {notification.Data?.Id}");

                // Mercado Pago envía notificaciones de tipo "payment"
                if (notification.Type == "payment" && notification.Data?.Id != null)
                {
                    var paymentId = notification.Data.Id;
                    Console.WriteLine($"💳 Payment ID: {paymentId}");

                    // ⭐ VALIDAR QUE paymentId NO SEA NULL
                    if (!paymentId.HasValue)
                    {
                        Console.WriteLine("❌ Payment ID es nulo");
                        return Ok();
                    }

                    // Obtener detalles completos del pago desde Mercado Pago
                    var paymentClient = new PaymentClient();
                    Payment payment = await paymentClient.GetAsync(paymentId.Value); // ⭐ USAR .Value

                    Console.WriteLine($"💰 Monto: {payment.TransactionAmount} {payment.CurrencyId}");
                    Console.WriteLine($"📊 Estado: {payment.Status}");
                    Console.WriteLine($"📧 Email: {payment.Payer?.Email}");
                    Console.WriteLine($"🔑 External Reference: {payment.ExternalReference}");

                    // Solo procesar pagos aprobados
                    if (payment.Status == "approved")
                    {
                        Console.WriteLine("✅ Pago aprobado - Guardando en BD...");

                        // Extraer metadata
                        var metadata = payment.Metadata;
                        var email = metadata?.ContainsKey("email") == true ? metadata["email"]?.ToString() : payment.Payer?.Email;
                        var nombre = metadata?.ContainsKey("nombre") == true ? metadata["nombre"]?.ToString() : payment.Payer?.FirstName;
                        var direccion = metadata?.ContainsKey("direccion") == true ? metadata["direccion"]?.ToString() : "No especificada";

                        // Preparar datos para guardar
                        var pagoData = new
                        {
                            mercadoPagoId = paymentId.ToString(),
                            montoTotal = payment.TransactionAmount,
                            moneda = payment.CurrencyId,
                            estado = payment.Status,
                            metodoPago = payment.PaymentMethodId,
                            ultimosDigitos = payment.Card?.LastFourDigits,
                            emailCliente = email,
                            nombreCliente = nombre,
                            direccionEnvio = direccion
                        };

                        Console.WriteLine("📤 Enviando a /api/pagos/guardar...");
                        Console.WriteLine($"📦 Datos: {System.Text.Json.JsonSerializer.Serialize(pagoData)}");

                        // Llamar al endpoint de PagoController
                        var baseUrl = _configuration["NgrokUrl"] ?? "http://localhost:5264";
                        var response = await _httpClient.PostAsJsonAsync($"{baseUrl}/api/pagos/guardar", pagoData);

                        if (response.IsSuccessStatusCode)
                        {
                            var result = await response.Content.ReadAsStringAsync();
                            Console.WriteLine("✅ Pago guardado exitosamente en BD");
                            Console.WriteLine($"📋 Respuesta: {result}");
                        }
                        else
                        {
                            var error = await response.Content.ReadAsStringAsync();
                            Console.WriteLine($"❌ Error guardando en BD: {error}");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"⏳ Pago en estado: {payment.Status} - No se guarda aún");
                    }
                }
                else
                {
                    Console.WriteLine($"ℹ️ Notificación ignorada - Tipo: {notification.Type}");
                }

                // SIEMPRE responder 200 OK para que Mercado Pago no reintente
                return Ok();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"💥 ERROR EN WEBHOOK: {ex.Message}");
                Console.WriteLine($"Stack: {ex.StackTrace}");

                // Igualmente responder 200 para evitar reintentos
                return Ok();
            }
        }

        [HttpGet("health")]
        public IActionResult Health() => Ok(new { status = "ok" });
    }

    // ========================================
    // 🟢 MODELOS DTO
    // ========================================
    public class PaymentRequestDto
    {
        [JsonPropertyName("items")]
        public List<ItemDto> Items { get; set; } = new();

        [JsonPropertyName("payer")]
        public PayerDto? Payer { get; set; }

        [JsonPropertyName("back_urls")]
        public BackUrlsDto? BackUrls { get; set; }

        [JsonPropertyName("auto_return")]
        public string? AutoReturn { get; set; }

        [JsonPropertyName("metadata")]
        public MetadataDto? Metadata { get; set; }
    }

    public class ItemDto
    {
        [JsonPropertyName("title")]
        public string? Title { get; set; }

        [JsonPropertyName("description")]
        public string? Description { get; set; }

        [JsonPropertyName("quantity")]
        public int Quantity { get; set; }

        [JsonPropertyName("unit_price")]
        public decimal UnitPrice { get; set; }

        [JsonPropertyName("currency_id")]
        public string? CurrencyId { get; set; }
    }

    public class PayerDto
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("surname")]
        public string? Surname { get; set; }

        [JsonPropertyName("email")]
        public string? Email { get; set; }

        [JsonPropertyName("phone")]
        public PhoneDto? Phone { get; set; }

        [JsonPropertyName("address")]
        public AddressDto? Address { get; set; }
    }

    public class PhoneDto
    {
        [JsonPropertyName("area_code")]
        public string? AreaCode { get; set; }

        [JsonPropertyName("number")]
        public string? Number { get; set; }
    }

    public class AddressDto
    {
        [JsonPropertyName("street_name")]
        public string? StreetName { get; set; }

        [JsonPropertyName("street_number")]
        public int? StreetNumber { get; set; }

        [JsonPropertyName("zip_code")]
        public string? ZipCode { get; set; }
    }

    public class BackUrlsDto
    {
        [JsonPropertyName("success")]
        public string? Success { get; set; }

        [JsonPropertyName("failure")]
        public string? Failure { get; set; }

        [JsonPropertyName("pending")]
        public string? Pending { get; set; }
    }

    public class MetadataDto
    {
        [JsonPropertyName("email")]
        public string? Email { get; set; }

        [JsonPropertyName("nombre")]
        public string? Nombre { get; set; }

        [JsonPropertyName("direccion")]
        public string? Direccion { get; set; }
    }

    // ⭐ DTO para recibir el webhook de Mercado Pago
    public class WebhookNotification
    {
        [JsonPropertyName("id")]
        public long? Id { get; set; }

        [JsonPropertyName("live_mode")]
        public bool LiveMode { get; set; }

        [JsonPropertyName("type")]
        public string? Type { get; set; }

        [JsonPropertyName("date_created")]
        public DateTime? DateCreated { get; set; }

        [JsonPropertyName("user_id")]
        public long? UserId { get; set; }

        [JsonPropertyName("api_version")]
        public string? ApiVersion { get; set; }

        [JsonPropertyName("action")]
        public string? Action { get; set; }

        [JsonPropertyName("data")]
        public WebhookData? Data { get; set; }
    }

    public class WebhookData
    {
        [JsonPropertyName("id")]
        public long? Id { get; set; }
    }
}