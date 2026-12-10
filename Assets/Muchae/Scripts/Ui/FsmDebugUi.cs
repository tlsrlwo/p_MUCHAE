using TMPro;
using UnityEngine;

namespace muchae
{
    public class FsmDebugUi : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI stateText;

        [SerializeField] private PlayerMovement playerMovement;
        [SerializeField] private PlayerBoardMovement boardMovement;

        private void Update()
        {
            if (boardMovement.enabled)
            {
                stateText.text = $"Board State: {boardMovement.CurrentStateName}";
            }
            else
            {
                stateText.text = $"Player State: {playerMovement.CurrentStateName}";
            }
        }
    }
}
