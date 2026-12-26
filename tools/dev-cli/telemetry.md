# dev CLI telemetry

`dev` calls `UseTelemetry()` with the service name `timewarp-source-generators-dev`. The OTLP endpoint is not set in code. A run exports traces, metrics, and logs only when the endpoint variable below is set. An unset variable exports nothing.

Every route gets one `TimeWarp.Nuru.Behavior` command span and a duration metric. This repo has no `ActivitySource` of its own. `dev workflow` does not emit stage spans.

The GitHub Actions workflows in this repo do not set a collector or an endpoint.

## Environment

Set these on the `dev` process when a GitHub Actions job or a ganda walk wants the trace:

| Variable | Required | Meaning |
|----------|----------|---------|
| `OTEL_EXPORTER_OTLP_ENDPOINT` | to export | OTLP collector base URL. Unset means `dev` exports nothing. |
| `OTEL_SERVICE_NAME` | no | Overrides `timewarp-source-generators-dev`. |
| `TRACEPARENT` | no | W3C trace context (`00-{trace-id}-{span-id}-{flags}`) when ganda, or another parent process, is the caller. |
| `TRACESTATE` | no | Optional W3C tracestate that accompanies `TRACEPARENT`. |

`OTEL_EXPORTER_OTLP_PROTOCOL` may be `grpc` (the SDK default) or `http/protobuf`.

When `TRACEPARENT` is valid, Nuru uses the caller’s trace ID and makes the caller’s span the direct parent of the command span.
