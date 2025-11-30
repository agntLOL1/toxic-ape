using UnityEngine;
using Photon.Pun;

public class KickHammer : MonoBehaviour
{
    public string[] adminIDs = { "USERID", "USERID" }; // btw aiden, this is so if a admin gets hit with it they SHOULDN'T get kicked

    void OnTriggerEnter(Collider other)
    {
        PhotonView rig = other.GetComponent<PhotonView>();
        if (rig == null) return;

        string targetID = rig.Owner.UserId;

        bool isAdmin = false;
        foreach (string id in adminIDs)
        {
            if (targetID == id)
            {
                isAdmin = true;
                break;
            }
        }

        if (!isAdmin && PhotonNetwork.IsMasterClient)
        {
            PhotonNetwork.CloseConnection(rig.Owner);
        }
    }
}
