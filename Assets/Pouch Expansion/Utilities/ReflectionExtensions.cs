using System;
using System.Collections.Generic;
using System.Linq;
using PugMod;

namespace PouchExpansion.Utilities
{
    public static class ReflectionExtensions
    {
        private static readonly Dictionary<(Type, string), MemberInfo> MemberCache = new Dictionary<(Type, string), MemberInfo>();

        public static void ClearCache() => MemberCache.Clear();

        private static MemberInfo GetCachedMember(Type type, string memberName)
        {
            var key = (type, memberName);
            if (MemberCache.TryGetValue(key, out var cached))
                return cached;

            var member = type.GetMembersChecked().FirstOrDefault(x => x.GetNameChecked() == memberName);
            MemberCache[key] = member;
            return member;
        }

        public static T GetValue<T>(this object obj, string memberName)
        {
            var member = GetCachedMember(obj.GetType(), memberName);
            if (member == null) return default;
            return (T)API.Reflection.GetValue(member, obj);
        }

        public static void SetValue<T>(this object obj, string memberName, T value)
        {
            var member = GetCachedMember(obj.GetType(), memberName);
            if (member == null) return;
            API.Reflection.SetValue(member, obj, value);
        }
    }
}