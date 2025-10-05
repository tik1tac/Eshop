using Prometheus;

namespace EShop.Shared.Metrics;

public class MetricRegistory
{
    // --- Общие технические метрики ---
    public static readonly Counter HttpRequestsTotal = Prometheus.Metrics.CreateCounter(
        "http_requests_total",
        "Total number of HTTP requests",
        new CounterConfiguration { LabelNames = new[] { "method", "endpoint", "status_code" } }
    );

    public static readonly Histogram HttpRequestDuration = Prometheus.Metrics.CreateHistogram(
        "http_request_duration_seconds",
        "Duration of HTTP requests",
        new HistogramConfiguration
        {
            LabelNames = new[] { "method", "endpoint" },
            Buckets = Histogram.ExponentialBuckets(0.01, 2, 10) // 10ms → 10s
        }
    );

    // --- Catalog Service ---
    public static readonly Counter ProductsCreatedTotal = Prometheus.Metrics.CreateCounter(
        "catalog_products_created_total",
        "Total number of products created",
        new CounterConfiguration { LabelNames = new[] { "category" } }
    );

    public static readonly Gauge StockGauge = Prometheus.Metrics.CreateGauge(
        "catalog_stock_count",
        "Current stock count by category",
        new GaugeConfiguration { LabelNames = new[] { "category" } }
    );

    // --- Basket Service ---
    public static readonly Counter BasketCreatedTotal = Prometheus.Metrics.CreateCounter(
        "basket_created_total",
        "Total number of baskets created",
        new CounterConfiguration { LabelNames = new[] { "userId" } }
    );

    public static readonly Gauge BasketItemsGauge = Prometheus.Metrics.CreateGauge(
        "basket_items_count",
        "Current items in basket",
        new GaugeConfiguration { LabelNames = new[] { "userId" } }
    );

    // --- Orders Service ---
    public static readonly Counter OrdersCreatedTotal = Prometheus.Metrics.CreateCounter(
        "orders_created_total",
        "Total number of orders created",
        new CounterConfiguration { LabelNames = new[] { "userId" } }
    );

    public static readonly Histogram OrderProcessingDuration = Prometheus.Metrics.CreateHistogram(
        "order_processing_duration_seconds",
        "Duration of order processing",
        new HistogramConfiguration
        {
            LabelNames = new[] { "status" },
            Buckets = Histogram.ExponentialBuckets(0.1, 2, 8) // 100ms → 12s
        }
    );
    public static readonly Histogram DbQueryDuration =
    Prometheus.Metrics.CreateHistogram("catalog_db_query_duration_seconds",
        "Database query duration",
        new HistogramConfiguration
        {
            Buckets = Histogram.ExponentialBuckets(0.01, 2, 10),
            LabelNames = new[] { "operation", "table" }
        });

    // --- Auth Service ---
    public static readonly Counter UserLoginsTotal = Prometheus.Metrics.CreateCounter(
        "auth_user_logins_total",
        "Total number of user logins",
        new CounterConfiguration { LabelNames = new[] { "provider" } }
    );

    public static readonly Counter RefreshTokensTotal = Prometheus.Metrics.CreateCounter(
        "auth_refresh_tokens_total",
        "Total number of refresh tokens issued"
    );
}
