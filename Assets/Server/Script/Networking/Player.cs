using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon;
using TMPro;
using Photon.Pun;

public class Player : MonoBehaviourPun, IPunObservable
{
    // Start is called before the first frame update
    public Rigidbody rb;

    float x, z;

       public float speed =3f;

    private float heath = 100;

    public TextMeshProUGUI heathText;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        PhotonNetwork.SendRate = 40;
        PhotonNetwork.SerializationRate = 40;
    }

    // Update is called once per frame
    void Update()
    {
        //player controls their object
        if (photonView.IsMine)
        {
            x = Input.GetAxisRaw("Horizontal");
            z = Input.GetAxisRaw("Vertical");
            
        }
        else
        {

        }
    }

    private void FixedUpdate()
    {
        heathText.text = heath.ToString();

        if (photonView.IsMine)
        {
            rb.AddForce(new Vector3(x, 0, z) * speed);

        }
        else
        {

        }
    }


    //RUN WHEN THIS SCRIPT IN PhotonView's "Observe"
    //Call function every Rate to sync
    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        if (stream.IsWriting)  //If true, this client should add data to the stream to send it.
        {
            stream.SendNext(heath); //add data to send
        }
        else if (stream.IsReading) //If true, this client should read data send by another client. 
        {
            heath = (float)stream.ReceiveNext(); //read next data
        }
    }


    [PunRPC]
    void Damege()
    {
        heath -= 20;

        if (photonView.IsMine)
        {

            Debug.Log(" || This Client Dadmge :" + heath);
        }
        else
        {
            Debug.Log(" || Orther Client Dadmge :" + heath);
        }
    }

    [PunRPC]
    void ChatMessage(string a, string b)
    {
        Debug.Log(string.Format("ChatMessage {0} {1}", a, b));
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            if (photonView.IsMine)
            {
                Debug.Log( " || RPC");
                photonView.RPC("Damege", RpcTarget.All);
                //photonView.RPC("ChatMessage", PhotonTargets.All, "jup", "and jup.");
                //Damege();
            }
        }
    }
}
