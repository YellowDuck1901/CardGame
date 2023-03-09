using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIMatchManager : MonoBehaviour
{
    public static UIMatchManager instance;
    /// <summary>
    /// Each Variable bellow is present to one scene in game.
    /// Data type is List<GameObject> support to store list GameObject in that scene.
    /// </summary>
    [Header("Scene")]
    [Space(5)]

    [Space(10)]

    /// <summary>
    /// Parent GameObject is GameObject which store list children GameObject
    /// Variable bellow use for case you need load list gameobject into parent GameObject
    /// EX: Load list Card into CollectionCard
    /// </summary>
    [Header("Parent GameObject")]
    [Space(5)]

    [Space(10)]

    /// <summary>
    /// Variables bellow will be updated one or more times in game
    /// </summary>
    [Header("Loading Data")]
    [Space(5)]
    //Create Card Scene
    [SerializeField] TextMeshProUGUI T_Turn;
    [SerializeField] TextMeshProUGUI T_RightAttack;
    [SerializeField] TextMeshProUGUI T_ACT_SkipTurn;


    [Space(10)]

    [Header("Button Event")]
    [Space(5)]


    [SerializeField] Button ACT_SkipTurn;


   

    private void Awake()
    {
        //DontDestroyOnLoad(gameObject);
        if (instance != null && instance != this)
        {
            Debug.LogError("UIManager have 2");
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }
    }

    void Start()
    {

        if (SceneManager.GetActiveScene().name.Equals("Home"))
        {

            #region Register Event Load Data
            #endregion

            #region Add Button Event

            #endregion
        }
    }


   

    #region LoadDataFunction
    #endregion

    #region Get Set
    

    public string Turn
    {
        get { return T_Turn.text; }
        set { this.T_Turn.text = value; }
    }

    public string RightAttack
    {
        get { return T_RightAttack.text; }
        set { this.T_RightAttack.text = value; }
    }

    public string TextButton_ACT_SkipTurn
    {
        get { return T_ACT_SkipTurn.text; }
        set { this.T_ACT_SkipTurn.text = value; }
    }

    public Button GetACT_SkipTurn
    {
        get { return this.ACT_SkipTurn; }
    }
    #endregion

}
