using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.Utilities;
using static UnityEngine.Rendering.DebugUI;

public class MovementController : MonoBehaviour
{
    Rigidbody2D rb;
    private PieceBase[] activePieces;

    [SerializeField] private Sprite[] keySprites = new Sprite[8];
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        GameManager.instance.onStartShipMode += StartShipMode;
        
    }

    private void OnDisable()
    {
        GameManager.instance.onStartShipMode -= StartShipMode;

    }

    private void StartShipMode()
    {
        activePieces = GetComponent<BuildController>().GetActivePieces();
        for(int i = 0; i < activePieces.Length; i++)
        {
            if (activePieces[i] == null) continue;
            activePieces[i].SetParentRigidbody(rb);
            if (keySprites[i] == null) continue;
            activePieces[i].SetActiveKey(keySprites[i]);
        }
        
    }

    private void OnKeypressA(InputValue value)
    {
        ProcessKey(0, Convert.ToBoolean(value.Get<float>()));
    }

    private void OnKeypressS(InputValue value)
    {
        ProcessKey(1, Convert.ToBoolean(value.Get<float>()));
    }

    private void OnKeypressD(InputValue value)
    {
        ProcessKey(2, Convert.ToBoolean(value.Get<float>()));
    }

    private void OnKeypressF(InputValue value)
    {
        ProcessKey(3, Convert.ToBoolean(value.Get<float>()));
    }

    private void OnKeypressJ(InputValue value)
    {
        ProcessKey(4, Convert.ToBoolean(value.Get<float>()));
    }

    private void OnKeypressK(InputValue value)
    {
        ProcessKey(5, Convert.ToBoolean(value.Get<float>()));
    }

    private void OnKeypressL(InputValue value)
    {
        ProcessKey(6, Convert.ToBoolean(value.Get<float>()));
    }

    private void OnKeypressSemiColon(InputValue value)
    {
        ProcessKey(7, Convert.ToBoolean(value.Get<float>()));
    }


    private void ProcessKey(int index, bool press)
    {

        if (GameManager.instance.State != GAME_STATE.SHIP) return;
        if (activePieces[index] == null)
        {
            Debug.Log("invalid input");
            return;
        }

        activePieces[index].ActivatePiece(press);
    }


}
