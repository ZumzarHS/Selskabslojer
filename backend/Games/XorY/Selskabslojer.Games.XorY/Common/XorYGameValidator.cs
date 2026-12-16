using Selskabslojer.Games.XorY.Configuration;
using Selskabslojer.Games.XorY.State;
using Selskabslojer.Platform.Application.Common.Results;

namespace Selskabslojer.Games.XorY.Common
{
    public static class XorYGameValidator
    {
        public static Result ValidateConfiguration(
            XorYConfiguration configuration)
        {
            if (string.IsNullOrWhiteSpace(configuration.OptionX) ||
                string.IsNullOrWhiteSpace(configuration.OptionY))
            {
                return Result.Failure(XorYGameErrors.InvalidConfiguration);
            }

            if (configuration.OptionX == configuration.OptionY)
            {
                return Result.Failure(XorYGameErrors.InvalidConfiguration);
            }

            if (configuration.Questions is null ||
                configuration.Questions.Count == 0)
            {
                return Result.Failure(XorYGameErrors.InvalidConfiguration);
            }

            foreach (var question in configuration.Questions)
            {
                if (question is null ||
                    string.IsNullOrWhiteSpace(question.Text) ||
                    question.CorrectAnswer is not ("X" or "Y"))
                {
                    return Result.Failure(XorYGameErrors.InvalidConfiguration);
                }
            }

            return Result.Success();
        }

        public static Result ValidateState(
            GameState state,
            XorYConfiguration configuration)
        {
            // 1. Validate current question index
            if (state.CurrentQuestionIndex < 0 ||
                state.CurrentQuestionIndex >= configuration.Questions.Count)
            {
                return Result.Failure(XorYGameErrors.InvalidState);
            }

            // 2. Validate answers
            if (state.Answers is null)
                return Result.Failure(XorYGameErrors.InvalidState);

            foreach (var answer in state.Answers)
            {
                if (answer is null ||
                    answer.Answer is not ("X" or "Y"))
                {
                    return Result.Failure(XorYGameErrors.InvalidState);
                }
            }

            // 3. Ensure each player has answered only once
            if (state.Answers
                .Select(a => a.MemberId)
                .Distinct()
                .Count() != state.Answers.Count)
            {
                return Result.Failure(XorYGameErrors.InvalidState);
            }

            return Result.Success();
        }
    }
}
