using System.Threading;
using System.Threading.Tasks;

using FluentValidation;

using StorIA.Core.Application.Commands;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;

namespace StorIA.Application.Validators
{
    public class CreateFieldCommandValidator : AbstractValidator<CreateFieldCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateFieldCommandValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(v => v.Name).NotEmpty().MaximumLength(200);
            RuleFor(v => v.Type).IsInEnum();
            RuleFor(v => v.ParentId)
                .MustAsync(BeAValidParent)
                .WithMessage("ParentId must refer to a field of type Object or Array.");
        }

        private async Task<bool> BeAValidParent(Guid? parentId, CancellationToken cancellationToken)
        {
            if (parentId == null)
            {
                return true;
            }

            var parentField = await _unitOfWork.FieldDefinitions.GetByIdAsync(parentId.Value);
            return parentField != null && (parentField.Type == DataType.Object || parentField.Type == DataType.Array);
        }
    }
}
