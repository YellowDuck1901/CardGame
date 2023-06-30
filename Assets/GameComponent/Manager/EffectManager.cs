using Assets.GameComponent.Card.CardComponents.Script.UI;
using Assets.GameComponent.Card.Logic;
using Assets.GameComponent.Card.Logic.Effect.Buff_And_Debuff_Stats;
using Assets.GameComponent.Card.Logic.ConditionTrigger.Round;
using Assets.GameComponent.Card.Logic.Effect.Destroy;
using Assets.GameComponent.Card.Logic.Effect.Gain;
using Assets.GameComponent.Card.Logic.RegisterLocalEvent;
using Assets.GameComponent.Card.Logic.TargetObject;
using Assets.GameComponent.Card.Logic.TargetObject.Select;
using Assets.GameComponent.Card.LogicCard;
using Assets.GameComponent.Card.LogicCard.ConditionTrigger.Summon;
using Assets.GameComponent.Card.LogicCard.ListLogic.Effect;
using Assets.GameComponent.Manager;
using Card;
using ExitGames.Client.Photon;
using Microsoft.Win32;
using Photon.Pun;
using Photon.Realtime;
using PlayFab.ClientModels;
using PlayFab.GroupsModels;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text.RegularExpressions;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static Assets.GameComponent.Card.Logic.TargetObject.Select.SelectTargetPlayer;
//using static Assets.GameComponent.Card.Logic.TargetObject.SelectTargetObject;
using static K_Player;
using static UnityEngine.Rendering.DebugUI;
using Assets.GameComponent.Card.Logic.Effect;
using Assets.GameComponent.Card.Logic.Have;
using UnityEngine.Rendering.VirtualTexturing;
using Assets.GameComponent.Card.Logic.Effect.CreateCard;
using Assets.GameComponent.Card.Logic.ConditionTrigger.CardStatus;
using static EventGameHandler;
using static Assets.GameComponent.Card.Logic.Have.Have.AbstractHaveTargetData;
using System.Diagnostics.Eventing.Reader;
using static Assets.GameComponent.Card.Logic.Have.Have.AbstractHaveTargetData.HavePlayerTarget.AbstractHavePlayerTargetData;
using static Assets.GameComponent.Card.Logic.Have.Have.AbstractHaveTargetData.HavePlayerTarget.AbstractHavePlayerTargetData.HavePlayerTargetValue.HavePlayerTargetValueData;
using static Assets.GameComponent.Card.Logic.Have.Have.AbstractHaveTargetData.HaveCardTarget.AbstractHaveCardTargetData;
using static Assets.GameComponent.Card.Logic.Have.Have.AbstractHaveTargetData.HaveCardTarget.AbstractHaveCardTargetData.HaveCardTargetValue.HaveCardTargetValueData;
using Assets.GameComponent.Card.Logic.Effect.Store;

public class EffectManager : MonoBehaviourPun
{
    public static EffectManager Instance;
    public enum EffectStatus
    {
        none,
        running,
        success,
        fail
    }
    public EffectStatus status = EffectStatus.none;
    private void Awake()
    {
        //DontDestroyOnLoad(gameObject);
        if (Instance != null && Instance != this)
        {
            UnityEngine.Debug.LogError("EffectManager have 2");
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    private void OnEnable()
    {
        PhotonNetwork.NetworkingClient.EventReceived += NetworkingClient_EventReceived;
    }

    private void OnDisable()
    {
        PhotonNetwork.NetworkingClient.EventReceived -= NetworkingClient_EventReceived;
    }

    private void Start()
    {
        this.RegisterListener(EventID.OnEndRound, param => StartCoroutine(OnEndRound(param as MatchManager)));
        this.RegisterListener(EventID.OnCardDamaged, param => StartCoroutine(OnCardDamaged(param as MonsterCard)));

        this.RegisterListener(EventID.OnGainedAttribute, AttributeName => OnGainedAttribute(AttributeName as string));

    }

    private IEnumerator OnCardDamaged(MonsterCard monsterCard)
    {
        Debug.Log("OnCardDamaged");
        if (isObjectRegised(typeof(CardDamaged).Name, monsterCard, out var abstractData))
        {
            var Actions = abstractData.Action;
            yield return StartCoroutine(ExcuteAction(monsterCard, Actions));
        }
        //print(string.Join(", ", ObjectRegisteds.Keys));
        //if (ObjectRegisteds.ContainsKey(nameof(CardDamaged)))
        //{
        //    var list = ObjectRegisteds[nameof(CardDamaged)];

        //    foreach (var RegisterCardDamaged in list)
        //    {
        //        Debug.Log("OnCardDamaged 2 ");
        //        (var abstractData, var register) = RegisterCardDamaged;
        //        var Actions = abstractData.Action;
        //        yield return StartCoroutine(ExcuteAction(register, Actions));
        //    }
        else
        {
            print(this.debug("No register for OnCardDamaged "));
        }
    }

    private void OnGainedAttribute(string attributeName)
    {
        if (attributeName.Equals(nameof(IEffectAttributes.IsCharming)))
        {

        }
    }

    private IEnumerator OnEndRound(MatchManager matchManager)
    {
        Debug.Log("da vao OnEndRound");
        print(string.Join(", ", ObjectRegisteds.Keys));
        if (ObjectRegisteds.ContainsKey(nameof(End)))
        {
            var list = ObjectRegisteds[nameof(End)];

            foreach (var RegisterEndRound in list)
            {
                Debug.Log("da vao OnEndRound 1");
                (var abstractData, var register) = RegisterEndRound;
                var Actions = abstractData.Action;
                yield return StartCoroutine(ExcuteAction(register, Actions));
            }
        }
        else
        {
            print(this.debug("No register for end "));
        }
    }

    private void NetworkingClient_EventReceived(EventData obj)
    {
        var args = obj.GetData();
        switch ((RaiseEvent)obj.Code)
        {
            case RaiseEvent.EFFECT_EXCUTE:
                {
                    // abstractEffect, selectTarget, targetType, targetID
                    var senderPlayerSide = args.senderPlayerSide as string;
                    var effect = args.abstractEffect as AbstractEffect;
                    var selectTarget = args.selectTarget as AbstractSelectTargetObject;
                    var targetType = args.targetType as string;
                    var targetID = (int)args.targetID;

                    print(this.debug("Effect async Execute", new
                    {
                        effect,
                        selectTarget,
                        targetType,
                        targetID
                    }));
                    /*
                     * the target player be equal is "You" then:
                     * in the localside of sender: target is "You"
                     * in ther opponent' localside of sender: target must be "Opponent" because "You" inside the reciver mean "Opponent"
                     */
                    if (string.Compare(MatchManager.instance.localPlayer.side, senderPlayerSide, true) != 0)
                    {
                        if (selectTarget != null)
                        {
                            if (selectTarget is SelectTargetPlayer selectPlayer)
                            {
                                selectPlayer.SelectTarget = selectPlayer.SelectTarget == PlayerTarget.You ? PlayerTarget.Opponent : PlayerTarget.You;
                            }
                            else if (selectTarget is SelectTargetCard selectCard)
                            {
                                selectCard.owner = selectCard.owner == CardOwner.You ? CardOwner.Opponent : CardOwner.You;
                            }
                            if (effect is CreateCard createCard)
                            {
                                createCard.owner = createCard.owner == CardOwner.You ? CardOwner.Opponent : CardOwner.You;
                            }
                        }
                    }

                    StartCoroutine(EffectAction(effect, selectTarget, targetType, targetID));
                    break;
                }
            case RaiseEvent.EFFECT_UPDATE_STATUS:
                print(this.debug("update effect status", new
                {
                    status = Enum.GetName(typeof(EffectStatus), args.status)
                }));
                this.status = args.status;
                break;

        };
        //if ((RaiseEvent)obj.Code == RaiseEvent.EFFECT_EXCUTE)
        //{
        //    // abstractEffect, selectTarget, targetType, targetID
        //    var senderPlayerSide = args.senderPlayerSide as string;
        //    var effect = args.abstractEffect as AbstractEffect;
        //    var selectTarget = args.selectTarget as AbstractSelectTargetObject;
        //    var targetType = args.targetType as string;
        //    var targetID = (int)args.targetID;

        //    print(this.debug("Effect async Execute", new
        //    {
        //        effect,
        //        selectTarget,
        //        targetType,
        //        targetID
        //    }));
        //    /*
        //     * the target player be equal is "You" then:
        //     * in the localside of sender: target is "You"
        //     * in ther opponent' localside of sender: target must be "Opponent" because "You" inside the reciver mean "Opponent"
        //     */
        //    if (string.Compare(MatchManager.instance.localPlayer.side, senderPlayerSide, true) != 0)
        //    {
        //        if (selectTarget != null)
        //        {
        //            if (selectTarget is SelectTargetPlayer selectPlayer)
        //            {
        //                selectPlayer.SelectTarget = selectPlayer.SelectTarget == PlayerTarget.You ? PlayerTarget.Opponent : PlayerTarget.You;
        //            }
        //            else if (selectTarget is SelectTargetCard selectCard)
        //            {
        //                selectCard.owner = selectCard.owner == CardOwner.You ? CardOwner.Opponent : CardOwner.You;
        //            }
        //        }
        //    }

        //    StartCoroutine(EffectAction(effect, selectTarget, targetType, targetID));
        //}
        //if ((RaiseEvent)obj.Code == RaiseEvent.EFFECT_UPDATE_STATUS)
        //{
        //    print(this.debug("update effect status", new
        //    {
        //        status = Enum.GetName(typeof(EffectStatus), args.status)
        //    }));
        //    this.status = args.status;
        //}
    }
    private CardBase GetTargetCard(SelectTargetCard selectCard, int targetPhotonID)
    {
        CardBase CardTarget = null;
        CardPlayer CardOwner = null;
        switch (selectCard.owner)
        {
            case global::CardOwner.You:
                CardOwner = MatchManager.instance.localPlayer;
                break;

            case global::CardOwner.Opponent:
                CardOwner = MatchManager.instance.localPlayer == MatchManager.instance.redPlayer ? MatchManager.instance.bluePlayer : MatchManager.instance.redPlayer; ;
                break;
        }

        if (CardOwner != null)
        {
            switch (selectCard.cardPosition)
            {
                case CardPosition.InDeck:
                    //CardTarget = CardOwner.deck._cards.Where(monsterCard => monsterCard != null && monsterCard.photonView.ViewID == targetPhotonID).FirstOrDefault();
                    CardTarget = CardOwner.deck.PeekWithPhoton(targetPhotonID);
                    break;
                case CardPosition.InGraveyard:
                    //TODO: get card from Graveyard
                    break;
                case CardPosition.InHand:
                    CardTarget = CardOwner.hand._cards.Where(monsterCard => monsterCard != null && monsterCard.photonView.ViewID == targetPhotonID).FirstOrDefault();
                    break;
                case CardPosition.InFightField:
                    CardTarget = CardOwner.fightZones.Where(zone => zone.monsterCard != null && zone.monsterCard.photonView.ViewID == targetPhotonID).Select(zone => zone.monsterCard).FirstOrDefault();
                    break;
                case CardPosition.InSummonField:
                    CardTarget = CardOwner.summonZones.Where(zone => zone.monsterCard != null && zone.monsterCard.photonView.ViewID == targetPhotonID).Select(zone => zone.monsterCard).FirstOrDefault();
                    break;
                default: print(this.debug("not found card position")); break;
            }
        }
        return CardTarget;
    }
    private IEnumerator EffectAction(AbstractEffect effect, AbstractSelectTargetObject selectTargetObject, string TargetType, int targetPhotonID)
    {

        if (effect != null)
        {
            /*
             * get the target with the select object data and target ID
             */
            if (effect is BuffStats buffstarts)
            {
                yield return BuffStats(buffstarts, GetTargetCard(selectTargetObject as SelectTargetCard, targetPhotonID) as MonsterCard);
            }
            else if (effect is Dame dame)
            {
                yield return Dame(dame, GetTargetObject(selectTargetObject, targetPhotonID));

            }
            else if (effect is Gain gain)
            {
                yield return Gain(gain, GetTargetObject(selectTargetObject, targetPhotonID));
            }
            else if (effect is Heal heal)
            {
                yield return Heal(heal, GetTargetObject(selectTargetObject, targetPhotonID));
            }
            else if (effect is DestroyObject destroy)
            {
                yield return DestroyObject(destroy, GetTargetObject(selectTargetObject, targetPhotonID));
            }
            //else if (effect is CreateCard createCard)
            //{
            //    yield return CreateCard(createCard, GetTargetObject(selectTargetObject, targetPhotonID));
            //}
            else
            {
                print(this.debug("Not found type of effect", new
                {
                    effect.GetType().Name
                }));
            }
        }

        yield return null;
    }

    private object GetTargetObject(AbstractSelectTargetObject selectTargetObject, int targetPhotonID)
    {
        object target = null;
        if (selectTargetObject is SelectTargetCard selectTargetCard)
        {
            target = GetTargetCard(selectTargetCard, targetPhotonID);
        }
        else if (selectTargetObject is SelectTargetPlayer selectTargetPlayer)
        {
            target = GetTargetPlayer(selectTargetPlayer);
        }
        return target;
    }

    private CardPlayer GetTargetPlayer(SelectTargetPlayer selectTargetPlayer)
    {
        if (selectTargetPlayer.SelectTarget == PlayerTarget.You)
            return MatchManager.instance.localPlayer;
        else if (selectTargetPlayer.SelectTarget == PlayerTarget.Opponent)
        {
            return MatchManager.instance.localPlayer == MatchManager.instance.redPlayer ? MatchManager.instance.bluePlayer : MatchManager.instance.redPlayer; ;
        }
        else
        {
            print(this.debug("Can not find value of target Player", new
            {
                target = selectTargetPlayer.SelectTarget.ToString()
            }));
        }
        return null;
    }

    public IEnumerator None()
    {
        print(this.debug());
        yield return new WaitForSeconds(2.0f);
    }
    public IEnumerator OnBeforeSummon(object register, Action summonAction)
    {
        /*
         * some thing onBefore summon action just running on local
         */
        print(this.debug("Status at start Before summon", new { status }));

        print(this.debug("Start Before summon", new
        {
            name = typeof(BeforeSummon).Name,
            register = register.ToString()
        }));
        /*
         * if the register have been regis for event before summon (request for summon this monster) excute effect
         * else (not regist) summon monster without effect
         */
        if (isObjectRegised(typeof(BeforeSummon).Name, register, out var abstractData))
        {
            status = EffectStatus.running;
            if (register is CardBase cardBase)
            {
                /*
                 * card summoned be own by localPlayer
                 * then excute action and effect
                 * else wait until all effect have been run from the owner
                 */
                if (cardBase.CardPlayer == MatchManager.instance.localPlayer)
                {
                    var Actions = abstractData.Action; //get all action in after summon event
                    print(this.debug("Object registed", new
                    {
                        NumberAction = Actions.Count,
                    }));

                    yield return StartCoroutine(ExcuteAction(register, Actions)); //excute all action
                }
                else
                {
                    print(this.debug("not the owner"));
                }
                //else
                //{
                //    //yield return new WaitUntil(() => this.status != EffectStatus.running); //wait until Finish Event have been 
                //}
                /*
                 * get the result effect execute
                 */
                if (status == EffectStatus.success)
                {
                    print(this.debug("Before summon success summon monster)"));
                    summonAction(); //summon the monster
                }
                else
                {
                    print(this.debug("Before summon fail (Can not summon the monster)", new
                    {
                        status = status.ToString()
                    }));
                }

            }
            else
            {
                print(this.debug("not monster card"));
                summonAction(); //use the card 
            }
        }
        else
        {
            print(this.debug("Object does not regis"));
            /*
             * if the register have not been regis for event before summon do as normal
             */
            summonAction(); //summon the monster
        }
        yield return null;
    }
    public IEnumerator OnAfterSummon(object register)
    {
        print(this.debug("Status at start after summon", new { status }));


        print(this.debug("Start After summon", new
        {
            name = typeof(AfterSummon).Name,
            register = register.ToString()
        }));
        /*
         * if the register have been regis for event after summon excute effect
         * else (not regist) do not any thing
         */
        if (isObjectRegised(typeof(AfterSummon).Name, register, out var abstractData))
        {
            status = EffectStatus.running;
            if (register is CardBase cardBase)
            {
                print(this.debug("register is monster card"));
                /*
                  * card summoned be own by localPlayer
                  * then excute action and effect
                  * else wait until all effect have been run from the owner
                  */
                if (cardBase.CardPlayer == MatchManager.instance.localPlayer)
                {
                    print(this.debug("player is the owner of card registed for after summon"));

                    var Actions = abstractData.Action; //get all action in after summon event
                    print(this.debug("Object registed", new
                    {
                        NumberAction = Actions.Count,
                    }));

                    yield return StartCoroutine(ExcuteAction(register, Actions)); //excute all action
                }
                else
                {
                    print(this.debug("player is not the owner of card registed for after summon just watting"));
                    yield return new WaitUntil(() => this.status != EffectStatus.running);
                    print(this.debug("Status at effect after summon done", new { status }));
                }

                if (cardBase is SpellCard spellCard)
                {
                    Destroy(spellCard.gameObject); //destroy spell card after use
                }
            }//else not monster card then use without doing any effect
        } //else continue;
        yield return null;
    }



    private IEnumerator ExcuteAction(object register, List<AbstractData> Actions)
    {
        foreach (var action in Actions)
        {
            if (action is SelectTarget selectAction) //get each action and execute it, here is select card
            {

                print(this.debug("is SelectCardAction Action", new { actionName = action.GetType().Name }));
                yield return StartCoroutine(ActionSelectTarget(register, selectAction));
            }
            else if (action is AllMonsterCardInYourField autoSelectInYourField)
            {
                print(this.debug("is SelectCardAction Action", new { actionName = action.GetType().Name }));
                yield return StartCoroutine(ActionSelectTarget(register, autoSelectInYourField));
            }
            else if (action is SelfTarget self)
            {
                print(this.debug("Self target Action", new { actionName = action.GetType().Name, register }));
                yield return StartCoroutine(ActionSelf(register, self));
            }
            else if (action is SelectStrongest strongest)
            {
                print(this.debug("is SelectCardAction Action", new { actionName = action.GetType().Name }));
                yield return StartCoroutine(ActionSelectTarget(register, strongest));
            }
            else if (action is RegisterLocalEvent registerLocalEvent)
            {
                print(this.debug("is RegisterLocalEvent Action", new { actionName = action.GetType().Name }));
                yield return StartCoroutine(ActionRegisterLocalEvent(register, registerLocalEvent));
            }
            else if (action is Have have)
            {
                print(this.debug("is RegisterLocalEvent Action", new { actionName = action.GetType().Name }));
                yield return StartCoroutine(ActionHaveCondition(register, have));
            }
            else
            {
                print(this.debug("Action dose not available"));
            }
        }
        /*
         * when player throw action have been execute all action then finish the effect process
         */
        print(this.debug("End execute action", new { status = this.status.ToString() }));
        if (this.status == EffectStatus.running)
        {
            yield return StartCoroutine(UpdateEffectStatusEvent(EffectStatus.success));
        }
    }

    public IEnumerator ActionHaveCondition(object register, Have have)
    {
        int number = 0;
        if (have.target is HavePlayerTarget playerTarget)
        {
            CardPlayer player;
            CardPlayer red = MatchManager.instance.redPlayer;
            CardPlayer blue = MatchManager.instance.bluePlayer;

            if (playerTarget.playerTarget == PlayerTarget.You)
            {
                player = MatchManager.instance.localPlayer;
            }
            else
            {
                player = MatchManager.instance.localPlayer == red ? blue : red;
            }

            if (playerTarget.data is HavePlayerTargetValue values)
            {
                if (values.value is HavePlayerTargetValueHP hp)
                {
                    number = player.hp.Number;
                }
            }
        }
        else if (have.target is HaveCardTarget cardTarget)
        {

            CardOwner owner = cardTarget.owner;
            CardPosition position = cardTarget.position;
            CardType type = cardTarget.type;

            print(this.debug("Have Card Target", new
            {
                owner,
                position,
                type
            }));

            List<CardBase> CardTargets = null;
            CardPlayer CardOwner = null;
            switch (owner)
            {
                case global::CardOwner.You:
                    CardOwner = MatchManager.instance.localPlayer;
                    break;

                case global::CardOwner.Opponent:
                    CardOwner = MatchManager.instance.localPlayer == MatchManager.instance.redPlayer ? MatchManager.instance.bluePlayer : MatchManager.instance.redPlayer; ;
                    break;
            }

            print(this.debug("Card Owner is", new
            {
                CardOwner
            }));

            if (CardOwner != null)
            {
                switch (position)
                {
                    case CardPosition.InDeck:
                        //CardTarget = CardOwner.deck._cards.Where(monsterCard => monsterCard != null && monsterCard.photonView.ViewID == targetPhotonID).FirstOrDefault();
                        CardTargets = CardOwner.deck.GetAll();
                        break;
                    case CardPosition.InGraveyard:
                        //TODO: get card from Graveyard
                        break;
                    case CardPosition.InHand:
                        CardTargets = CardOwner.hand.GetAllCardInHand();
                        break;
                    case CardPosition.InFightField:
                        CardTargets = CardOwner.fightZones.Where(zone => zone.monsterCard != null).Select(zone => zone.monsterCard as CardBase).ToList();
                        break;
                    case CardPosition.InSummonField:
                        CardTargets = CardOwner.summonZones.Where(zone => zone.monsterCard != null).Select(zone => zone.monsterCard as CardBase).ToList();
                        break;
                    default: print(this.debug("not found card position")); break;
                }
            }

            print(this.debug("List card target", new
            {
                CardTargets.Count
            }));

            if (cardTarget.data is HaveCardTargetValue values)
            {
                if (values.value is HaveCardTargetValueHP hp)
                {
                    print(this.debug("Card HP"));
                }
                else if (values.value is HaveCardTargetValueATTACK attack)
                {
                    print(this.debug("Card ATTACK"));
                }
            }
            else if (cardTarget.data is HaveCardTargetAttribute attr)
            {

                number = CardTargets.Where(card => compareCardEffectAttributes(card as IEffectAttributes, attr as IEffectAttributes)).Count();
                print(this.debug("Card Attribute", new
                {
                    number
                }));
            }
        }

        //if (have.SelectTargetObject is SelectTargetCard targetCard)
        //{
        //    var owner = targetCard.owner;
        //    var position = targetCard.cardPosition;
        //    var cardType = targetCard.cardType;

        //    CardPlayer CardOwner = null;

        //    switch (owner)
        //    {
        //        case global::CardOwner.You:
        //            CardOwner = MatchManager.instance.localPlayer;
        //            break;

        //        case global::CardOwner.Opponent:
        //            CardOwner = MatchManager.instance.localPlayer == MatchManager.instance.redPlayer ? MatchManager.instance.bluePlayer : MatchManager.instance.redPlayer; ;
        //            break;
        //    }

        //    List<CardBase> listcard = null;
        //    if (CardOwner != null)
        //    {

        //        switch (position)
        //        {
        //            case CardPosition.InDeck:

        //                break;
        //            case CardPosition.InGraveyard:
        //                //TODO: get card from Graveyard
        //                break;
        //            case CardPosition.InHand:
        //                break;
        //            case CardPosition.InFightField:
        //                break;
        //            case CardPosition.InSummonField:
        //                listcard = CardOwner.summonZones.Where(zone => zone.monsterCard != null).Select(zone => zone.monsterCard as CardBase).ToList();
        //                break;
        //            default: print(this.debug("not found card position")); break;
        //        }
        //    }

        //    var countCard = listcard.Where(card => compareCardEffectAttributes(card as IEffectAttributes, targetCard as IEffectAttributes)).Count();
        print(this.debug("Process check condition", new
        {
            have.compare,
            respone = number,
            request = have.number
        }));

        bool result = false;
        switch (have.compare)
        {
            case Have.compareType.more:
                result = number > have.number;

                break;
            case Have.compareType.less:
                result = number < have.number;

                break;
            case Have.compareType.equal:
                result = number == have.number;

                break;
            case Have.compareType.moreEqual:
                result = number >= have.number;
                break;
            case Have.compareType.lessEqual:
                result = number <= have.number;

                break;
            default:
                break;
        }
        print(this.debug("result check", new
        {
            result
        }));
        if (result)
        {
            if (register is CardBase cardBase)
            {
                print(this.debug("Action self", new
                {
                    cardBase
                }));
                yield return StartCoroutine(routine: ExecuteEffects(register, have.Effect, new SelectTargetCard
                {
                    cardPosition = cardBase.Position,
                    cardType = cardBase.CardType,
                    owner = CardOwner.You
                }, cardBase));//excute effect
            }
        }
        else
        {
            print(this.debug("not enough condition", new
            {
                result,
                number
            }));
        }
        //}
        yield return null;
    }

    private bool compareCardEffectAttributes(IEffectAttributes obj1, IEffectAttributes obj2)
    {
        print(this.debug("compare Attribute", new
        {
            obj1_IsCharming = obj1.IsCharming,
            obj2_IsCharming = obj2.IsCharming,
            obj1_IsTreating = obj1.IsTreating,
            obj2_IsTreating = obj2.IsTreating,
            obj1_IsDominating = obj1.IsDominating,
            obj2_IsDominating = obj2.IsDominating,
            obj1_IsBlockAttack = obj1.IsBlockAttack,
            obj2_IsBlockAttack = obj2.IsBlockAttack,
            obj1_IsBlockDefend = obj1.IsBlockDefend,
            obj2_IsBlockDefend = obj2.IsBlockDefend
        }));
        return
        obj1.IsCharming == obj2.IsCharming &&
        obj1.IsTreating == obj2.IsTreating &&
        obj1.IsDominating == obj2.IsDominating &&
        obj1.IsBlockAttack == obj2.IsBlockAttack &&
        obj1.IsBlockDefend == obj2.IsBlockDefend;
    }

    private IEnumerator ActionRegisterLocalEvent(object register, RegisterLocalEvent registerLocalEvent)
    {
        if (register is CardBase cardBase)
        {
            if (registerLocalEvent.EventID == EventID.OnEndRound)
            {
                List<AbstractData> abstractDatas = new List<AbstractData>();
                abstractDatas.Add(new SelfTarget { Effect = registerLocalEvent.Effect });
                var abstracCondition = new End { Action = abstractDatas };
                EffectRegistor(abstracCondition, register);
            }
            if (registerLocalEvent.EventID == EventID.OnCardDamaged)
            {
                List<AbstractData> abstractDatas = new List<AbstractData>();
                abstractDatas.Add(new SelfTarget { Effect = registerLocalEvent.Effect });
                var abstracCondition = new CardDamaged { Action = abstractDatas };
                EffectRegistor(abstracCondition, register);
            }
        }
        yield return null;
    }

    private IEnumerator ActionSelf(object register, SelfTarget self)
    {
        if (register is CardBase cardBase)
        {
            print(this.debug("Action self", new
            {
                cardBase
            }));
            yield return StartCoroutine(routine: ExecuteEffects(register, self.Effect, new SelectTargetCard
            {
                cardPosition = cardBase.Position,
                cardType = CardType.Monster,
                owner = CardOwner.You
            }, cardBase));//excute effect
        }
        yield return null;
    }

    IEnumerator UpdateEffectStatusEvent(EffectStatus status)
    {
        print(this.debug("send Update effect status to", new { status }));
        object[] datas = new object[] { (int)status };
        RaiseEventOptions raiseEventOptions = new RaiseEventOptions { Receivers = ReceiverGroup.All };
        PhotonNetwork.RaiseEvent((byte)RaiseEvent.EFFECT_UPDATE_STATUS, datas, raiseEventOptions, SendOptions.SendUnreliable);

        yield return new WaitUntil(() => this.status == status);
        print(this.debug("effect status update success", new { this.status }));
        yield return null;
    }

    private IEnumerator ActionSelectTarget(object register, SelectStrongest strongest)
    {
        print(this.debug("SELECT STRONGEST"));
        foreach (var item in strongest.SelectTargetObjects)
        {
            yield return StartCoroutine(SelectManager.Instance.SelectAllCardInField(item));
            print(this.debug("LIST COUNT: ", new
            {
                SelectManager.Instance.SelectTargetQueue.Count
            }));
            var count = SelectManager.Instance.SelectTargetQueue.Count;
            List<MonsterCard> monsterInSummon = new List<MonsterCard>();
            for (int i = 0; i < count; i++) //xét qua từng card trên summon field
            {
                var card = SelectManager.Instance.SelectTargetQueue.Dequeue();
                if (card is MonsterCard monsterCard)
                {
                    monsterInSummon.Add(monsterCard);
                }
                else
                {
                    print(this.debug("NOT MONS CARD"));
                }
            }
            int strongestAttack = monsterInSummon.Max(x => x.Attack);
            // lấy được list monster có ATK cao nhất
            List<MonsterCard> strongestATK = monsterInSummon.Where(x => x.Attack == strongestAttack).ToList();
            print(this.debug("STRONGEST ATK: ", new
            {
                ATK = strongestAttack,
            }));
            // nếu có nhiều monster có ATK == nhau or not
            MonsterCard strongestMonster;
            if (strongestATK.Count == 1)
            {
                strongestMonster = strongestATK[0];
            }
            else
            { //xét đến monster có HP cao nhất
                int strongestHp = monsterInSummon.Max(x => x.Hp);
                List<MonsterCard> strongestHP = monsterInSummon.Where(x => x.Hp == strongestHp).ToList();

                print(this.debug("STRONGEST HP", new
                {
                    HP = strongestHp
                }));
                if (strongestHP.Count == 1)
                {
                    strongestMonster = strongestHP[0];
                }
                else
                { // nếu có 2 mons có HP bằng nhau, thì lấy mons đầu tiên trong list
                    strongestMonster = strongestHP[0];
                }
            }
            if (strongestMonster != null)
            {
                print(this.debug("EXECUTE STRONGEST EFF"));
                yield return StartCoroutine(routine: ExecuteEffects(register, item.Effect, item.SelectTargetObject, (CardBase)strongestMonster));//excute effect
            }

        }
        yield return null;
    }
    private IEnumerator ActionSelectTarget(object register, AllMonsterCardInYourField allMonsterCardInYourField)
    {
        print("ACTION SELECT TARGET");
        foreach (var item in allMonsterCardInYourField.SelectTargetObjects)
        {
            yield return StartCoroutine(SelectManager.Instance.SelectAllCardInField(item));
            print(this.debug("LIST COUNT: ", new
            {
                SelectManager.Instance.SelectTargetQueue.Count
            }));

            var count = SelectManager.Instance.SelectTargetQueue.Count;
            for (int i = 0; i < count; i++)
            {
                var card = SelectManager.Instance.SelectTargetQueue.Dequeue();
                print(this.debug("Object Card Type: ", new
                {
                    cardtype = card.GetType(),
                    SelectManager.Instance.SelectTargetQueue.Count
                }));
                if (card is CardBase)
                {
                    yield return StartCoroutine(routine: ExecuteEffects(register, item.Effect, item.SelectTargetObject, (CardBase)card));//excute effect
                }
                else
                {
                    print("NOT CARD BASE");
                }
            }
        }


        yield return null;
    }
    private IEnumerator ActionSelectTarget(object register, SelectTarget SelectTarget)
    {
        print(this.debug());
        if (SelectTarget != null)
        {
            print(this.debug("Select card data", new
            {
                number = SelectTarget.SelectTargetObjects.Count,
            }));
            /*
             * Player select card action
             */
            SelectManager.Instance.SelectTargetQueue.Clear();
            yield return StartCoroutine(SelectManager.Instance.SelectTargets(SelectTarget.SelectTargetObjects));
            foreach (var selectitem in SelectTarget.SelectTargetObjects) //get subsciption of select card action
            {
                if (selectitem.SelectTargetObject != null) //select option with Type target (Player or card)
                {
                    /*
                     * check the target object type
                     */
                    if (selectitem.SelectTargetObject is SelectTargetPlayer selectPlayer)
                    {
                        yield return StartCoroutine(routine: ExecuteEffects(register, selectitem.Effect, selectitem.SelectTargetObject, GetTargetPlayer(selectPlayer)));//excute effect
                    }
                    else if (selectitem.SelectTargetObject is SelectTargetCard selectCard)
                    {
                        print(this.debug(null, new
                        {
                            owner = selectCard.owner.ToString(),
                            cardPosition = selectCard.cardPosition.ToString(),
                            cardType = selectCard.cardType.ToString()
                        }));

                        if (SelectManager.Instance.SelectTargetQueue.Count >= 1)
                        {
                            yield return StartCoroutine(routine: ExecuteEffects(register, selectitem.Effect, selectitem.SelectTargetObject, (CardBase)SelectManager.Instance.SelectTargetQueue.Dequeue()));//excute effect
                        }
                        else
                        {
                            print(this.debug("not enought target card"));
                            yield return StartCoroutine(UpdateEffectStatusEvent(EffectStatus.fail));
                            break;
                        }

                        print(this.debug("Effect of selected card", new
                        {
                            number = selectitem.Effect.Count,
                        }));
                    }
                    else if (selectitem.SelectTargetObject is SelectTargetAny selectAny)
                    {
                        yield return StartCoroutine(SelectManager.Instance.SelectAny());
                        if (SelectManager.Instance.SelectTargetQueue.Count >= 1)
                        {
                            var targetSelected = SelectManager.Instance.SelectTargetQueue.Dequeue();

                            if (targetSelected is CardBase CardSelected)
                            {
                                var positionCardSelected = CardSelected.Position;
                                var ownerCardSelected = MatchManager.instance.localPlayer == CardSelected.CardPlayer ? CardOwner.You : CardOwner.Opponent;
                                var TypeCardSelected = CardSelected is MonsterCard ? CardType.Monster : CardType.Spell;
                                yield return StartCoroutine(routine: ExecuteEffects(register, selectitem.Effect, new SelectTargetCard { cardPosition = positionCardSelected, cardType = TypeCardSelected, owner = ownerCardSelected }, CardSelected));//excute effect
                            }
                            else if (targetSelected is CardPlayer PlayerSelected)
                            {
                                //TODO: effect with player selected
                                print(this.debug("player selected!"));
                            }
                        }
                        else
                        {
                            print(this.debug("select fail !"));
                        }
                    }
                    else
                    {
                        print(this.debug("selectitem.SelectFilter is null"));
                        yield return StartCoroutine(UpdateEffectStatusEvent(EffectStatus.fail));
                        break;
                    }
                }
            }
        }
        else
        {
            print(this.debug("SelectTarget null"));
            yield return StartCoroutine(UpdateEffectStatusEvent(EffectStatus.fail));

            //UpdateEffectStatusEvent(EffectStatus.fail);
        }
        yield return null;
    }

    public IEnumerator ExecuteEffects<T>(object register, List<AbstractEffect> effects, AbstractSelectTargetObject selectTargetObject, T target) where T : MonoBehaviourPun
    {
        foreach (var effect in effects)
        {
            int pitchCount = 0;
            if (effect.pitch != null)
            {
                List<MonsterCard> cardList = new List<MonsterCard>();

                for (int i = 0; i < effect.pitch.Length; i++)
                {
                    var pitch = effect.pitch[i];
                    //var listObjectPitch = new List<MonoBehaviourPun>();
                    var owner = pitch.owner;
                    var position = pitch.position;
                    var type = pitch.cardType;
                    var region = pitch.regionCard;
                    CardPlayer CardOwner = null;

                    switch (owner)
                    {
                        case global::CardOwner.You:
                            CardOwner = MatchManager.instance.localPlayer;
                            break;

                        case global::CardOwner.Opponent:
                            CardOwner = MatchManager.instance.localPlayer == MatchManager.instance.redPlayer ? MatchManager.instance.bluePlayer : MatchManager.instance.redPlayer; ;
                            break;
                    }

                    switch (position)
                    {
                        case CardPosition.InFightField:
                            break;

                        case CardPosition.InSummonField:
                            cardList = CardOwner.summonZones.Where(zone => zone.monsterCard != null).Select(zone => zone.monsterCard).ToList();
                            //foreach (var item in monsterInSummonField)
                            //{
                            //    if (!cardList.Contains(item))
                            //    {
                            //        cardList.Add(item);
                            //    }
                            //}
                            break;
                        case CardPosition.InHand:
                            cardList = CardOwner.hand.GetAllCardInHand().Select(cardbase => cardbase as MonsterCard).ToList();
                            //foreach (var item in monsterInHand)
                            //{
                            //    if (!cardList.Contains(item))
                            //    {
                            //        cardList.Add(item);
                            //    }
                            //}
                            break;
                    }

                    if (region != RegionCard.Any)
                    {
                        cardList.RemoveAll(card => card.RegionCard != region);
                    }

                    if (cardList.Contains(register)) //nếu cardlist chứa thằng đki, remove it
                    {
                        cardList.Remove(register as MonsterCard);
                    }

                    //foreach (var il in cardList)
                    //{
                    //    if (effect is BuffStats buffStats)
                    //    {
                    //        ExecuteEffectEvent(buffStats, selectTargetObject, target);
                    //    }
                    //    else if (effect is Dame dame)
                    //    {
                    //        ExecuteEffectEvent(dame, selectTargetObject, target);
                    //    }
                    //    else if (effect is Gain gain)
                    //    {
                    //        ExecuteEffectEvent(gain, selectTargetObject, target);
                    //    }
                    //    else if (effect is Heal heal)
                    //    {
                    //        ExecuteEffectEvent(heal, selectTargetObject, target);
                    //    }
                    //    else
                    //    {
                    //        print(this.debug("Not found type of effect"));
                    //    }
                    //}
                }
                pitchCount += cardList.Count;
            }
            print(this.debug("Pitch: ", new
            {
                pitchCount
            }));
            do
            {
                if (effect is BuffStats buffStats)
                {
                    ExecuteEffectEvent(buffStats, selectTargetObject, target);
                }
                else if (effect is Dame dame)
                {
                    ExecuteEffectEvent(dame, selectTargetObject, target);
                }
                else if (effect is Gain gain)
                {
                    ExecuteEffectEvent(gain, selectTargetObject, target);
                }
                else if (effect is Heal heal)
                {
                    ExecuteEffectEvent(heal, selectTargetObject, target);
                }
                else if (effect is DestroyObject destroy)
                {
                    ExecuteEffectEvent(destroy, selectTargetObject, target);
                }
                else if (effect is CreateCard createCard)
                {
                    //createCard.GainEffect(register, this);
                    yield return StartCoroutine(CreateCard(createCard, this));


                    print(this.debug("CREATE CARD SUCCESS"));
                    //ExecuteEffectEvent(createCard, selectTargetObject, target);
                    //StartCoroutine(EffectAction(effect, selectTarget, targetType, targetID));

                }
                else
                {
                    print(this.debug("Not found type of effect"));
                }
            } while (--pitchCount > 0);
        }
        yield return null;
    }

    private IEnumerator TempStoreAction<T>(TempStore tempStore, object register, T target, EffectManager effectManager)
    {
        if (register is MonoBehaviourPun pun)
        {
            print(this.debug("Need an pun object Id to store "));
            TempStore.AddToStore(pun.photonView.ViewID, target);
        }
        else
        {
            print(this.debug("Need an pun object Id to store "));
        }
        yield return null;
    }

    public void ExecuteEffectEvent<T>(AbstractEffect AbstractEffect, AbstractSelectTargetObject selectTargetObject, T target) where T : MonoBehaviourPun
    {
        print(this.debug("Excute an effect", new
        {
            AbstractEffect.GetType().Name
        }));
        var sender = MatchManager.instance.localPlayer.side;
        var effectType = AbstractEffect.GetType().Name;
        var effectData = JsonUtility.ToJson(AbstractEffect);

        var targetType = target.GetType().Name;
        var targetID = target.photonView.ViewID;

        var selectTargetObjectType = selectTargetObject.GetType().Name;
        var selectTargetObjectJson = JsonUtility.ToJson(selectTargetObject);

        object[] datas = new object[] { sender, effectType, effectData, targetType, targetID, selectTargetObjectType, selectTargetObjectJson };
        print(this.debug("Event photon EFFECT_EXCUTE", new
        {
            sender = datas[0] as string,
            type = datas[1] as string, //type effect
            json = datas[2] as string,// json string

            targetType = datas[3] as string,//target type
            targetID = (int)datas[4], //target photon id

            selectType = datas[5] as string,
            selectJson = datas[6] as string
        }));
        RaiseEventOptions raiseEventOptions = new RaiseEventOptions { Receivers = ReceiverGroup.All };
        PhotonNetwork.RaiseEvent((byte)RaiseEvent.EFFECT_EXCUTE, datas, raiseEventOptions, SendOptions.SendUnreliable);
    }

    //event action
    private IEnumerator BuffStats(BuffStats buffstarts, MonsterCard target)
    {
        print(this.debug());
        if (buffstarts != null)
        {
            if (target != null)
            {
                buffstarts.GainEffect(target, this);
            }
            else
            {
                print(this.debug("target null"));
            }
        }
        else
        {
            print(this.debug("buffstarts null"));
        }
        yield return null;
    }

    private IEnumerator Dame(Dame dame, object target)
    {
        print(this.debug());
        if (dame != null)
        {
            if (target != null)
            {
                if (target is CardPlayer player)
                {
                    player.hp.Number -= dame.number;
                }
                else if (target is MonsterCard card)
                {
                    card.Hp -= dame.number;
                }
            }
            else
            {
                print(this.debug("target null"));
            }
        }
        else
        {
            print(this.debug("Dame null"));
        }

        yield return null;
    }

    private IEnumerator Heal(Heal heal, object target)
    {
        print(this.debug());
        if (heal != null)
        {
            if (target != null)
            {
                if (target is CardPlayer player)
                {
                    player.hp.Number += heal.number;
                }
                else if (target is MonsterCard card)
                {
                    card.Hp += heal.number;
                }
            }
            else
            {
                print(this.debug("target null"));
            }
        }
        else
        {
            print(this.debug("Dame null"));
        }

        yield return null;
    }

    private IEnumerator Gain(Gain gain, object target)
    {
        if (gain != null && target != null)
        {
            if (target is MonsterCard monster)
            {
                print(this.debug($"Gain effect for {monster}"));
                gain.GainEffect(monster, this);

            }
        }
        else
        {
            print(this.debug("not avaiable"));
        }
        yield return null;
    }

    private IEnumerator DestroyObject(DestroyObject destroy, object target)
    {
        if (destroy != null && target != null)
        {
            if (target is MonsterCard monster)
            {
                print(this.debug($"Gain effect for {monster}"));
                destroy.GainEffect(monster, this);

            }
        }
        else
        {
            print(this.debug("not avaiable"));
        }
        yield return null;
    }

    public enum CreateCardStatus
    {
        None, Success, Running, Failed
    }
    public IEnumerator CreateCard(CreateCard createCard, object target)
    {
        print(this.debug("IE CreateCard", new
        {
            createCard,
            target
        }));
        if (createCard != null && target != null)
        {
            print(this.debug("1", new
            {
                createCard,
                target
            }));

            createCard.GainEffect(target, this);
        }
        //}
        //if(target is MonsterCard monster)
        //} else
        //{
        //    print(this.debug("not monster card", new
        //    {
        //        target.GetType().Name
        //    }));
        //}
        else
        {
            print(this.debug(" create card not avaiable"));
        }
        yield return null;
    }
    #region Setup

    /// <summary>
    /// registor an event for an registor Data
    /// </summary>
    Dictionary<string, List<Tuple<AbstractCondition, object>>> ObjectRegisteds = new Dictionary<string, List<Tuple<AbstractCondition, object>>>();

    /// <summary>
    /// regis an event for an registor
    /// </summary>
    /// <param name="event">an event that extend from AbstractCondition</param>
    /// <param name="registor">can be player or card</param>
    public void EffectRegistor(AbstractCondition @event, object registor)
    {
        print(this.debug());
        string key = @event.GetType().Name;
        List<Tuple<AbstractCondition, object>> list;
        if (ObjectRegisteds.TryGetValue(key, out list))
        {
            print(this.debug("Event registed, add registor", new { eventName = key, registor = registor.ToString() }));
            // The key already exists, add to the list
            list.Add(new Tuple<AbstractCondition, object>(@event, registor));
            print(this.debug("add into keys,", new
            {
                key,
                list.Count
            }));
        }
        else
        {
            print(this.debug("Event don't registed yet, create and add first registor", new { eventName = key, registor = registor.ToString() }));
            // The key does not exist, create a new list
            list = new List<Tuple<AbstractCondition, object>>
            {
                new Tuple<AbstractCondition, object>(@event, registor)
            };
            ObjectRegisteds.Add(key, list);
            print(this.debug("create keys,", new
            {
                key,
                list.Count
            }));
        }
    }
    //tool manager
    /// <summary>
    /// Check if an object is registered for a given event.
    /// </summary>
    /// <param name="event">string of type of event extend from AbstractCondition class </param>
    /// <param name="registor">can be card or player</param>
    /// <param name="condition"> the output when registor have been regis for event</param>
    /// <returns>is registor have been registed for event</returns>
    private bool isObjectRegised(string @event, object registor, out AbstractCondition condition)
    {
        print(this.debug("check object regis for event", new { registor = registor.ToString() }));
        List<Tuple<AbstractCondition, object>> list;
        if (ObjectRegisteds.TryGetValue(@event, out list))
        {
            // The key exists, check the list
            var tuple = list.FirstOrDefault(t => t.Item1.GetType().Name == @event && t.Item2 == registor);
            if (tuple != null)
            {


                // Found a matching tuple, assign the output parameter to its Item1
                condition = tuple.Item1;
                print(this.debug("Found a matching", new
                {
                    condition = condition.GetType().Name,
                    registor = registor.ToString()
                }));
                return true;
            }
            else
            {
                print(this.debug("No matching tuple, assign the output parameter to null"));
                // No matching tuple, assign the output parameter to null
                condition = null;
                return false;
            }
        }
        else
        {
            print(this.debug("The key does not exist, assign the output parameter to null"));
            // The key does not exist, assign the output parameter to null
            condition = null;
            return false;
        }
    }


}
#endregion
