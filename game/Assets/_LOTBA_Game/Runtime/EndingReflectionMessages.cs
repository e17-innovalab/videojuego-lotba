using UnityEngine;

namespace Lotba.Game
{
    public sealed class EndingReflectionMessages : MonoBehaviour
    {
        [SerializeField, TextArea(3, 8), InspectorName("Llegada a la meta")]
        private string finish;
        [SerializeField, TextArea(3, 8), InspectorName("Frenado voluntario")]
        private string brake;
        [SerializeField, TextArea(3, 8), InspectorName("Pérdida de control por choques")]
        private string collisions;
        [SerializeField, TextArea(3, 8), InspectorName("Otros finales")]
        private string fallback;

        public string Select(RunEnding ending, bool endedByCollisionOverload) => ending switch
        {
            RunEnding.Brake => brake,
            RunEnding.RouteComplete => finish,
            RunEnding.Overload when endedByCollisionOverload => collisions,
            _ => fallback
        };
    }
}
