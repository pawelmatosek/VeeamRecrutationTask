using FluentValidation;

namespace InputHandler
{
    /// <summary>
    /// Input description validator for input definition
    /// </summary>
    public class InputDescriptionValidator : AbstractValidator<InputDefinition>
    {
        /// <summary>
        /// Input description validator
        /// </summary>
        public InputDescriptionValidator() 
        {
            RuleFor(x => x.SourceLocation)
                .NotEmpty()
                .WithMessage("Source Location cannot be empty.");

            RuleFor(x => x.SourceLocation)
                .Must(x => !x.StartsWith("@\":/?*\""))
                .WithMessage("Source Location contains one of invalid characters: @\":/?*\"");

            RuleFor(x => x.SourceLocation)
                .Must(x => !x.StartsWith("\""))
                .WithMessage("Source Location contains invalid character: \\");

            RuleFor(x => x.DestinationLocation)
                .NotEmpty()
                .WithMessage("Destination Location cannot be empty.");

            RuleFor(x => x.DestinationLocation)
                .Must(x => !x.StartsWith("@\":/?*\""))
                .WithMessage("Destination Location contains one of invalid characters: @\":/?*\"");

            RuleFor(x => x.DestinationLocation)
                .Must(x => !x.StartsWith("\""))
                .WithMessage("Destination Location contains invalid character: \\");

            RuleFor(x => x.FileGeneration)
                .IsInEnum()
                .WithMessage("Provided value cannot be mapped to Enum value: FileGenerationType");

            RuleFor(x => x.CopyingFrequency)
                .InclusiveBetween(1, 12)
                .WithMessage("Copying frequency must be defined between 1 and 12 per minute");
        }
    }
}
