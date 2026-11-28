using EmployeeManagement.DTO;
using FluentValidation;
using FluentValidation.Validators;

namespace EmployeeManagement.Validator
{
    public class EmployeeValdator :AbstractValidator<EmployeeDTO>
    {
        public EmployeeValdator() {
            RuleFor(x => x.EmployeeName)
                .NotEmpty()

                .WithMessage("First Name Not Empty")

                .Must(name => !string.IsNullOrWhiteSpace(name))
                .WithMessage("First Name cannot be empty or whitespace")

                .MaximumLength(100)
                .WithMessage("Character should not exceed 100.")

                .MinimumLength(3)
                .WithMessage("Atleast 3 characters.").

                Must(name => !name.Any(char.IsDigit))
                .WithMessage("First Name cannot contain digits");

            RuleFor(x => x.EmailAddress)
                .NotEmpty()
                .WithMessage("Please Enter Email Address")

                .EmailAddress()
                .WithMessage("Please Enter Valid email Address.")

                .Must(name => !string.IsNullOrWhiteSpace(name))
                .WithMessage("First Name cannot be empty or whitespace");

            RuleFor(x => x.MobileNumber)
                .NotEmpty()
                .WithMessage("Enter Mobile Number")

                .MaximumLength(10)
                .WithMessage("Not Exceed 10 number");

            RuleFor(x => x.Salary)
                 .NotEmpty()
                  .WithMessage("Not be empty.");

                 

            RuleFor(x => x.JoiningDate)
                .NotEmpty();





        }
    }
}
