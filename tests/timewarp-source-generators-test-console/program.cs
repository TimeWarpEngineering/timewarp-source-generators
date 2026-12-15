#region Purpose
// Prints TW0001 fixture messages from kebab-case and PascalCase types.
// Fixtures cover kebab-case, multi-dot kebab partials, and one excluded PascalCase file.
#endregion

#region Design
// Smoke only: a clean build proves TW0001 and TW0007 raise no false positives on these fixtures.
// It cannot catch a missed diagnostic. The TW0001 true positives and exclusions are asserted in
// tests/timewarp-source-generators-analyzer-tests/file-name-rule-analyzer-tests.cs (task 055-001).
#endregion

KebabCaseTest kebabCaseTest = new();
Console.WriteLine($"Kebab-case test: {kebabCaseTest.GetTestMessage()}");

Console.WriteLine($"Multi-dot close-modal: {ApplicationStateCloseModal.ActionName}");
Console.WriteLine($"Multi-dot fetch-weather: {WeatherForecastsStateFetchWeatherForecasts.ActionName}");

PascalCaseTest pascalCaseTest = new();
Console.WriteLine($"PascalCase test: {pascalCaseTest.GetPascalMessage()}");
