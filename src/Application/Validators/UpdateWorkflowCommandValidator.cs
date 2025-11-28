using FluentValidation;

using StorIA.Core.Application.Commands;

namespace StorIA.Application.Validators
{
    public class UpdateWorkflowCommandValidator : AbstractValidator<UpdateWorkflowCommand>
    {
        public UpdateWorkflowCommandValidator()
        {
            RuleFor(v => v.Name).NotEmpty().MaximumLength(200);
            RuleFor(v => v.TriggerEvent).NotEmpty();
            RuleFor(v => v.BpmnDefinition).NotEmpty().Must(BeAValidBpmnFile)
                .WithMessage("The BpmnDefinition must be a valid BPMN 2.0 XML file.");
        }

        private bool BeAValidBpmnFile(string bpmnDefinition)
        {
            if (string.IsNullOrWhiteSpace(bpmnDefinition))
            {
                return false;
            }
            try
            {
                var xmlDoc = new System.Xml.XmlDocument();
                xmlDoc.LoadXml(bpmnDefinition);
                return xmlDoc.DocumentElement != null && xmlDoc.DocumentElement.NamespaceURI.Contains("http://www.omg.org/spec/BPMN/20100524/MODEL");
            }
            catch
            {
                return false;
            }
        }
    }
}
