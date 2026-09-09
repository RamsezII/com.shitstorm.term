using System;
using System.Collections.Generic;

namespace _TERM_
{
    public sealed class CmdExecution
    {
        internal readonly Action<CmdContext> action;
        internal readonly Func<CmdContext, string> function;
        internal readonly Func<CmdContext, IEnumerator<CmdStep>> routine;
        internal readonly string error;
        internal readonly bool ready;

        //----------------------------------------------------------------------------------------------------------

        public static CmdExecution None() => new(action: EmptyAction);
        public static CmdExecution Action(in Action<CmdContext> action) => new(action: action);
        public static CmdExecution Function(in Func<CmdContext, string> function) => new(function: function);
        public static CmdExecution Routine(in Func<CmdContext, IEnumerator<CmdStep>> routine) => new(routine: routine);
        public static CmdExecution Error(in string error) => new(error: $"[ERROR] \"{error}\"");
        public static CmdExecution CodeNotImplemented(in object code) => new(error: $"{code.GetType()} '{code}' not implemented");
        public static CmdExecution CouldNotParseCode(in object code) => new(error: $"Cound not parse {code.GetType()} '{code}'");

        CmdExecution(
            in Action<CmdContext> action = null,
            in Func<CmdContext, string> function = null,
            in Func<CmdContext, IEnumerator<CmdStep>> routine = null,
            in string error = default
        )
        {
            this.action = action;
            this.function = function;
            this.routine = routine;
            this.error = error;
            ready = error == null;
        }

        //----------------------------------------------------------------------------------------------------------

        static void EmptyAction(CmdContext context)
        {
        }
    }
}