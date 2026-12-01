using System.Collections.Generic;
using Pug.UnityExtensions;

namespace PouchExpansion.Utilities
{
    internal static class NavHelper
    {
        public static void Link(UIelement from, UIelement to, Direction.Id dirFromTo)
        {
            var fromList = ListOf(from, dirFromTo);
            var toList = ListOf(to, Opposite(dirFromTo));

            if (fromList != null && !fromList.Contains(to)) fromList.Add(to);
            if (toList != null && !toList.Contains(from)) toList.Add(from);
        }

        public static void Unlink(UIelement from, UIelement to, Direction.Id dirFromTo)
        {
            ListOf(from, dirFromTo)?.Remove(to);
            ListOf(to, Opposite(dirFromTo))?.Remove(from);
        }

        private static List<UIelement> ListOf(UIelement e, Direction.Id d)
        {
            if (e == null) return null;

            e.topUIElements ??= new List<UIelement>();
            e.bottomUIElements ??= new List<UIelement>();
            e.leftUIElements ??= new List<UIelement>();
            e.rightUIElements ??= new List<UIelement>();
            e.childElements ??= new List<UIelement>();

            switch (d)
            {
                case Direction.Id.forward: return e.topUIElements;
                case Direction.Id.back: return e.bottomUIElements;
                case Direction.Id.left: return e.leftUIElements;
                case Direction.Id.right: return e.rightUIElements;
                default: return null;
            }
        }

        private static Direction.Id Opposite(Direction.Id d)
        {
            switch (d)
            {
                case Direction.Id.forward: return Direction.Id.back;
                case Direction.Id.back: return Direction.Id.forward;
                case Direction.Id.left: return Direction.Id.right;
                case Direction.Id.right: return Direction.Id.left;
                default: return d;
            }
        }
    }
}