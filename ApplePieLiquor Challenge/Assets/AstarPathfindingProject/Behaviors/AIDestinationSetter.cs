
using UnityEngine;

namespace Pathfinding
{
    [UniqueComponent(tag = "ai.destination")]
    [HelpURL("http://arongranberg.com/astar/docs/class_pathfinding_1_1_a_i_destination_setter.php")]
    public class AIDestinationSetter : VersionedMonoBehaviour
    {
        /// <summary>
        /// Objeto que a IA deve seguir.
        /// </summary>
        public Transform target;

        [Header("Configuração")]
        [SerializeField] private string tagDoTarget = "Jogador";

        IAstarAI ai;

        void OnEnable()
        {
            // Procura o objeto na cena através da Tag.
            GameObject objetoTarget = GameObject.FindGameObjectWithTag(tagDoTarget);

            if (objetoTarget != null)
            {
                target = objetoTarget.transform;
            }
            else
            {
                Debug.LogWarning(
                    gameObject.name +
                    ": Não foi encontrado nenhum objeto com a tag " +
                    tagDoTarget
                );
            }

            ai = GetComponent<IAstarAI>();

            if (ai != null)
            {
                ai.onSearchPath += Update;
            }
        }

        void OnDisable()
        {
            if (ai != null)
            {
                ai.onSearchPath -= Update;
            }
        }

        void Update()
        {
            if (target != null && ai != null)
            {
                ai.destination = target.position;
            }
        }
    }
}
