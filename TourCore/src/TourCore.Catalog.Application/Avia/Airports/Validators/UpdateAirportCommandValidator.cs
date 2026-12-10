using System.Collections.Generic;
using System.Linq;
using TourCore.Application.Avia.Airports.Commands;
using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;

namespace TourCore.Application.Avia.Airports.Validators
{
    public class UpdateAirportCommandValidator
    {
        public void ValidateAndThrow(UpdateAirportCommand command)
        {
            var errors = Validate(command);

            if (errors.Count > 0)
                throw new ValidationException(errors);
        }

        public IReadOnlyDictionary<string, string[]> Validate(UpdateAirportCommand command)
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

            if (command.CityId <= 0)
                AddError(errors, "CityId", ErrorCode.GreaterThanZero);

            if (string.IsNullOrWhiteSpace(command.Code))
                AddError(errors, "Code", ErrorCode.Required);
            else if (command.Code.Trim().Length > 5)
                AddError(errors, "Code", ErrorCode.MaxLength);

            if (string.IsNullOrWhiteSpace(command.Name))
                AddError(errors, "Name", ErrorCode.Required);
            else if (command.Name.Trim().Length > 100)
                AddError(errors, "Name", ErrorCode.MaxLength);

            if (!string.IsNullOrWhiteSpace(command.NameEn) &&
                command.NameEn.Trim().Length > 100)
            {
                AddError(errors, "NameEn", ErrorCode.MaxLength);
            }

            if (!string.IsNullOrWhiteSpace(command.IcaoCode) &&
                command.IcaoCode.Trim().Length > 5)
            {
                AddError(errors, "IcaoCode", ErrorCode.MaxLength);
            }

            if (!string.IsNullOrWhiteSpace(command.LetterCode) &&
                command.LetterCode.Trim().Length > 1)
            {
                AddError(errors, "LetterCode", ErrorCode.MaxLength);
            }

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
            return errors.ToDictionary(
                x => x.Key,
                x => x.Value.ToArray());
        }
    }
}
