using System;
using System.Collections.Generic;
using System.Linq;
using PugMod;

namespace BetterMinimap.Utilities
{
    public static class ReflectionExtensions
    {
        private static readonly Dictionary<(Type, string), MemberInfo> MemberCache =
            new Dictionary<(Type, string), MemberInfo>();

        public static void ClearCache() => MemberCache.Clear();

        private static MemberInfo GetCachedMember(Type type, string memberName)
        {
            var key = (type, memberName);
            if (MemberCache.TryGetValue(key, out var cached))
                return cached;

            var member = type.GetMembersChecked()
                .FirstOrDefault(x => x.GetNameChecked() == memberName);
            MemberCache[key] = member;
            return member;
        }

        public static object InvokeMethod(this object obj, string methodName, params object[] parameters)
        {
            var member = GetCachedMember(obj.GetType(), methodName);
            if (member == null) return null;
            return API.Reflection.Invoke(member, obj, parameters);
        }
    }
}