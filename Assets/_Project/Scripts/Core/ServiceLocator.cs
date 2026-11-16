using System;
using System.Collections.Generic;

namespace ZooChaos.Core
{
    /// <summary>
    /// Minimal service registry used instead of scattering singletons. Services are
    /// registered once by GameBootstrap and resolved by scene controllers.
    /// </summary>
    public static class ServiceLocator
    {
        private static readonly Dictionary<Type, object> Services = new Dictionary<Type, object>();

        /// <summary>Registers or replaces a service instance.</summary>
        public static void Register<T>(T service) where T : class
        {
            if (service == null)
            {
                throw new ArgumentNullException(nameof(service));
            }

            Services[typeof(T)] = service;
        }

        /// <summary>Gets a registered service or throws when bootstrap wiring is missing.</summary>
        public static T Get<T>() where T : class
        {
            if (TryGet(out T service))
            {
                return service;
            }

            throw new InvalidOperationException($"Service {typeof(T).Name} is not registered.");
        }

        /// <summary>Non-throwing lookup for optional services.</summary>
        public static bool TryGet<T>(out T service) where T : class
        {
            if (Services.TryGetValue(typeof(T), out object value))
            {
                service = value as T;
                return service != null;
            }

            service = null;
            return false;
        }

        /// <summary>Clears the registry. Tests use this between cases.</summary>
        public static void Clear()
        {
            Services.Clear();
        }
    }
}
