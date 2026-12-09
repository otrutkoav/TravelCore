using System.Collections.Generic;
using System.Linq;
using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Hotels.AccommodationPlacementRules.Commands;

namespace TourCore.Application.Hotels.AccommodationPlacementRules.Validators
{
    public class UpdateAccommodationPlacementRuleCommandValidator
    {
        public void ValidateAndThrow(UpdateAccommodationPlacementRuleCommand command)
        {
            var errors = Validate(command);

            if (errors.Count > 0)
                throw new ValidationException(errors);
        }

        public IReadOnlyDictionary<string, string[]> Validate(UpdateAccommodationPlacementRuleCommand command)
        {
            var errors = new Dictionary<string, List<string>>();

            if (command == null)
            {
                AddError(errors, "General", ErrorCode.Required);
                return ToResult(errors);
            }

            if (command.Id <= 0)
                AddError(errors, "Id", ErrorCode.GreaterThanZero);

            if (command.ExpectedRevision <= 0)
                AddError(errors, "Revision", ErrorCode.GreaterThanZero);

            if (command.AdultsCount < 0)
                AddError(errors, "AdultsCount", ErrorCode.Negative);

            if (command.ChildrenCount < 0)
                AddError(errors, "ChildrenCount", ErrorCode.Negative);

            return ToResult(errors);
        }

        private static void AddError(
            IDictionary<string, List<string>> errors,
            string field,
            string code)
        {
            if (!errors.ContainsKey(field))
                errors[field] = new List<string>();

            errors[field].Add(code);
        }

        private static IReadOnlyDictionary<string, string[]> ToResult(
            IDictionary<string, List<string>> errors)
        {
            return errors.ToDictionary(x => x.Key, x => x.Value.ToArray());
        }
    }
}
