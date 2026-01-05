using ExecutionManager;
using InputHandler;

Console.WriteLine("Welcome to Veam Recrutation Task of Pawel Matosek!");

InputCollector inputCollector = new();
InputDescriptionValidator inputValidator = new();

var inputValues = inputCollector.GatherInputValues();
inputValidator.Validate(inputValues);

ExecutionStrategyContext executionStrategyContext = new(inputValues);
executionStrategyContext.CopyFilesFromSourceToTarget();



