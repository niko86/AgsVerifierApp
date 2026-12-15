using AgsVerifierLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgsVerifierLibrary.Extensions
{
    public static class RuleErrorExtensions
    {
        public static bool Contains(this IEnumerable<RuleError> errors, string text)
        {
            return errors.Where(e => e.RuleName == text).Any();
        }

        public static bool Contains(this IEnumerable<RuleError> errors, int id)
        {
            return errors.Where(e => e.RuleId == id).Any();
        }
    }
}
