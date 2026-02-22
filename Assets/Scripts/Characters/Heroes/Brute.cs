using System.Collections.Generic;

public class Brute : BaseHeroCharacter
{
    protected override void Awake()
    {
        base.Awake();
        InitActionCards();
    }

    private void InitActionCards()
    {
        // Overwhelming Assault
        // Top: Attack 7 - Burned
        // Bottom: On the next 6 sources of damage, gain Shield 2
        HeroActionCard card1 = new HeroActionCard(this, "Overwhelming Assault", 61, 1);
        BaseActionData card1TopData1 = new BaseActionData(GetAction<BaseAttackAction>());
        card1TopData1.AttackAction.Damage = 6;
        BaseActionData card1BottomData1 = new BaseActionData(GetAction<SelfBuffAction>());
        card1BottomData1.Range = 0;
        CardBonusDefense cardBonusDefense1 = new();
        cardBonusDefense1.MitigatedDamage = 2;
        cardBonusDefense1.RemainingCount = 7;
        card1BottomData1.BuffAction.AddCardBonusEffect(cardBonusDefense1);
        card1.AddCardActionTop(card1TopData1);
        card1.AddCardActionBottom(card1BottomData1);

        card1.IsBurnedAfterUseTop = true;
        card1.IsBurnedAfterUseBottom = true;
        card1.IsOnGoingEffectBottom = true;

        // Shield Bash
        // Top: Attack 4 Stunned - Burned
        // Bottom: Shield 1 Self 
        HeroActionCard card2 = new HeroActionCard(this, "Shield Bash", 15, 2);
        BaseActionData card2TopData1 = new BaseActionData(GetAction<BaseAttackAction>());
        card2TopData1.AttackAction.Damage = 4;
        // card2TopData1.AddEffect(new StunEffect());
        card2TopData1.AddEffect(new StunEffect());
        card2TopData1.AddEffect(new PoisonEffect());
        BaseActionData card2BottomData1 = new BaseActionData(GetAction<ShieldAction>());
        card2BottomData1.Range = 0;
        card2BottomData1.BuffAction.ShieldValue = 1;

        card2.AddCardActionTop(card2TopData1);
        card2.AddCardActionBottom(card2BottomData1);
        card2.IsBurnedAfterUseTop = true;
        card2.IsBurnedAfterUseBottom = false;

        // Eye for an Eye
        // Top: Retaliate 2 Self
        // Bottom: Heal 2 Range 1
        HeroActionCard card3 = new HeroActionCard(this, "Eye for an Eye", 18, 3);
        BaseActionData card3TopData1 = new BaseActionData(GetAction<RetaliateAction>());
        card3TopData1.Range = 0;
        card3TopData1.BuffAction.RetaliateRange = 1;
        card3TopData1.BuffAction.RetaliateValue = 2;
        BaseActionData card3BottomData1 = new BaseActionData(GetAction<HealAction>());
        card3BottomData1.Range = 1;
        card3BottomData1.BuffAction.HealValue = 2;

        card3.AddCardActionTop(card3TopData1);
        card3.AddCardActionBottom(card3BottomData1);
        card3.IsBurnedAfterUseTop = false;
        card3.IsBurnedAfterUseBottom = false;

        // Leaping Cleave
        // Top: Attack 3 AOE-1
        // Bottom: Move 3 Jump
        HeroActionCard card4 = new HeroActionCard(this, "Leaping Cleave", 54, 4);
        BaseActionData card4TopData1 = new BaseActionData(GetAction<AOEAttackAction>());
        card4TopData1.AttackAction.IsAOEAttack = true;
        card4TopData1.AttackAction.AOEAttackType = 1;
        card4TopData1.AttackAction.Damage = 3;
        BaseActionData card4BottomData1 = new BaseActionData(GetAction<BaseMoveAction>());
        card4BottomData1.Range = 3;
        card4BottomData1.MoveAction.IsJump = true;

        card4.AddCardActionTop(card4TopData1);
        card4.AddCardActionBottom(card4BottomData1);
        card4.IsBurnedAfterUseTop = false;
        card4.IsBurnedAfterUseBottom = false;

        // Spare Dagger
        // Top: Attack 3 Range 3
        // Bottom: Attack 2
        HeroActionCard card5 = new HeroActionCard(this, "Spare Dagger", 27, 5);
        BaseActionData card5TopData1 = new BaseActionData(GetAction<BaseAttackAction>());
        card5TopData1.Range = 3;
        card5TopData1.AttackAction.Damage = 3;
        BaseActionData card5BottomData1 = new BaseActionData(GetAction<BaseAttackAction>());
        card5BottomData1.AttackAction.Damage = 2;

        card5.AddCardActionTop(card5TopData1);
        card5.AddCardActionBottom(card5BottomData1);
        card5.IsBurnedAfterUseTop = false;
        card5.IsBurnedAfterUseBottom = false;

        // Skewer
        // Top: Attack 3 Line 2
        // Bottom: Move 6 Burn
        HeroActionCard card6 = new HeroActionCard(this, "Skewer", 35, 6);
        BaseActionData card6TopData1 = new BaseActionData(GetAction<StraightLineAttackAction>());
        card6TopData1.AttackAction.IsLineAttack = true;
        card6TopData1.AttackAction.Damage = 3;
        card6TopData1.AttackAction.LineAttackRange = 2;
        BaseActionData card6BottomData1 = new BaseActionData(GetAction<BaseMoveAction>());
        card6BottomData1.Range = 6;

        card6.AddCardActionTop(card6TopData1);
        card6.AddCardActionBottom(card6BottomData1);
        card6.IsBurnedAfterUseTop = false;
        card6.IsBurnedAfterUseBottom = true;

        // Wall of Doom
        // Top: Shield 2, Retaliate 2 Burn
        // Bottom: Add +2 attack this turn
        HeroActionCard card7 = new HeroActionCard(this, "Wall of Doom", 20, 7);
        BaseActionData card7TopData1 = new BaseActionData(GetAction<ShieldAction>());
        card7TopData1.BuffAction.ShieldValue = 2;
        card7TopData1.Range = 0;
        BaseActionData card7TopData2 = new BaseActionData(GetAction<RetaliateAction>());
        card7TopData2.BuffAction.RetaliateValue = 2;
        card7TopData2.BuffAction.RetaliateRange = 1;
        card7TopData2.Range = 0;

        BaseActionData card7BottomData1 = new BaseActionData(GetAction<SelfBuffAction>());
        CardBonusAttack cardBonusAttack = new();
        cardBonusAttack.IsAppliedThisRoundOnly = true;
        cardBonusAttack.AttackBonus = 2;
        cardBonusAttack.RemainingCount = 10;
        card7BottomData1.BuffAction.AddCardBonusEffect(cardBonusAttack);
        card7BottomData1.Range = 0;
        card7.AddCardActionTop(card7TopData1);
        card7.AddCardActionTop(card7TopData2);
        card7.AddCardActionBottom(card7BottomData1);
        card7.IsBurnedAfterUseTop = true;
        card7.IsBurnedAfterUseBottom = false;

        // Provoking Roar
        // Top: Attack 2 Disarm
        // Bottom: Next source of damage this round suffer no damage
        HeroActionCard card8 = new HeroActionCard(this, "Provoking Roar", 10, 8);
        BaseActionData card8TopData1 = new BaseActionData(GetAction<BaseAttackAction>());
        card8TopData1.AttackAction.Damage = 2;
        card8TopData1.AddEffect(new DisarmEffect());

        BaseActionData card8BottomData1 = new BaseActionData(GetAction<SelfBuffAction>());
        CardBonusDefense cardBonusDefense8 = new();
        cardBonusDefense8.IsAppliedThisRoundOnly = true;
        cardBonusDefense8.RemainingCount = 1;
        cardBonusDefense8.IsNegateAllDamage = true;
        card8BottomData1.BuffAction.AddCardBonusEffect(cardBonusDefense8);
        card8BottomData1.Range = 0;
        card8.AddCardActionTop(card8TopData1);
        card8.AddCardActionBottom(card8BottomData1);
        card8.IsBurnedAfterUseTop = false;
        card8.IsBurnedAfterUseBottom = false;

        // Fatal Advance
        // Top: Kill 1 adjacent normal enemy
        // Bottom: Move 4
        HeroActionCard card9 = new HeroActionCard(this, "Fatal Advance", 40, 9);
        BaseActionData card9TopData1 = new BaseActionData(GetAction<BaseAttackAction>());
        card9TopData1.Range = 1;
        card9TopData1.AttackAction.IsInstantKill = true;
        BaseActionData card9BottomData1 = new BaseActionData(GetAction<BaseMoveAction>());
        card9BottomData1.Range = 4;

        card9.AddCardActionTop(card9TopData1);
        card9.AddCardActionBottom(card9BottomData1);
        card9.IsBurnedAfterUseTop = true;
        card9.IsBurnedAfterUseBottom = false;

        // Juggernaut
        // Top: Move 2 Attack 3
        // Bottom: On the next 3 sources of damage, suffer no damage
        HeroActionCard card10 = new HeroActionCard(this, "Juggernaut", 34, 10);
        BaseActionData card10TopData1 = new BaseActionData(GetAction<BaseMoveAction>());
        card10TopData1.Range = 2;
        BaseActionData card10TopData2 = new BaseActionData(GetAction<BaseAttackAction>());
        card10TopData2.AttackAction.Damage = 3;
        BaseActionData card10BottomData1 = new BaseActionData(GetAction<SelfBuffAction>());
        CardBonusDefense cardBonusDefense10 = new();
        cardBonusDefense10.IsNegateAllDamage = true;
        cardBonusDefense10.RemainingCount = 2;
        card10BottomData1.BuffAction.AddCardBonusEffect(cardBonusDefense10);
        card10BottomData1.Range = 0;

        card10.AddCardActionTop(card10TopData1);
        card10.AddCardActionTop(card10TopData2);
        card10.AddCardActionBottom(card10BottomData1);
        card10.IsBurnedAfterUseTop = false;
        card10.IsBurnedAfterUseBottom = true;

        // Brute Force
        // Top: Attack 2 AOE-2
        // Bottom: Move 2 Shield 2
        HeroActionCard card11 = new HeroActionCard(this, "Brute Force", 51, 11);
        BaseActionData card11TopData1 = new BaseActionData(GetAction<BaseAttackAction>());
        card11TopData1.Range = 1;
        card11TopData1.AttackAction.Damage = 2;
        card11TopData1.AttackAction.IsAOEAttack = true;
        card11TopData1.AttackAction.AOEAttackType = 2;

        BaseActionData card11BottomData1 = new BaseActionData(GetAction<BaseMoveAction>());
        card11BottomData1.Range = 2;
        BaseActionData card11BottomData2 = new BaseActionData(GetAction<ShieldAction>());
        card11BottomData2.Range = 0;
        card11BottomData2.BuffAction.ShieldValue = 2;

        card11.AddCardActionTop(card11TopData1);
        card11.AddCardActionBottom(card11BottomData1);
        card11.AddCardActionBottom(card11BottomData2);
        card11.IsBurnedAfterUseTop = false;
        card11.IsBurnedAfterUseBottom = false;

        // Devastating Hack
        // Top: Attack 8 Burned
        // Bottom: Loot 1
        HeroActionCard card12 = new HeroActionCard(this, "Devastating Hack", 27, 12);
        BaseActionData card12TopData1 = new BaseActionData(GetAction<BaseAttackAction>());
        card12TopData1.Range = 1;
        card12TopData1.AttackAction.Damage = 8;

        BaseActionData card12BottomData1 = new BaseActionData(GetAction<LootAction>());
        card12BottomData1.Range = 1;

        card12.AddCardActionTop(card12TopData1);
        card12.AddCardActionBottom(card12BottomData1);
        card12.IsBurnedAfterUseTop = true;
        card12.IsBurnedAfterUseBottom = false;

        // Unstoppable Charge
        // Top: Attack 5
        // Bottom: Move 4, Stun all adjacent enemy Burn
        HeroActionCard card13 = new HeroActionCard(this, "Unstoppable Charge", 86, 13);
        BaseActionData card13TopData1 = new BaseActionData(GetAction<BaseAttackAction>());
        card13TopData1.Range = 1;
        card13TopData1.AttackAction.Damage = 5;

        BaseActionData card13BottomData1 = new BaseActionData(GetAction<BaseMoveAction>());
        card13BottomData1.Range = 4;
        BaseActionData card13BottomData2 = new BaseActionData(GetAction<StunAction>());
        card13BottomData2.Range = 1;
        card13BottomData2.DebuffAction.IsRadius = true;

        card13.AddCardActionTop(card13TopData1);
        card13.AddCardActionBottom(card13BottomData1);
        card13.AddCardActionBottom(card13BottomData2);
        card13.IsBurnedAfterUseTop = false;
        card13.IsBurnedAfterUseBottom = true;

        // Skirmishing Maneuver
        // Top: Attack 2, Move 2, Attack 3
        // Bottom: Move 5 Jump
        HeroActionCard card14 = new HeroActionCard(this, "Skirmishing Maneuver", 29, 14);
        BaseActionData card14TopData1 = new BaseActionData(GetAction<BaseAttackAction>());
        card14TopData1.AttackAction.Damage = 2;
        BaseActionData card14TopData2 = new BaseActionData(GetAction<BaseMoveAction>());
        card14TopData2.Range = 2;
        BaseActionData card14TopData3 = new BaseActionData(GetAction<BaseAttackAction>());
        card14TopData3.AttackAction.Damage = 3;

        BaseActionData card14BottomData1 = new BaseActionData(GetAction<BaseMoveAction>());
        card14BottomData1.Range = 3;
        card14BottomData1.MoveAction.IsJump = true;

        card14.AddCardActionTop(card14TopData1);
        card14.AddCardActionTop(card14TopData2);
        card14.AddCardActionTop(card14TopData3);
        card14.AddCardActionBottom(card14BottomData1);
        card14.IsBurnedAfterUseTop = false;
        card14.IsBurnedAfterUseBottom = false;

        // Whirlwind
        // Top: Attack 5 Target all adjacent enemies
        // Bottom: Move 4
        HeroActionCard card15 = new HeroActionCard(this, "Whirlwind", 28, 15);
        BaseActionData card15TopData1 = new BaseActionData(GetAction<RadiusAttackAction>());
        card15TopData1.AttackAction.Damage = 4;

        BaseActionData card15BottomData1 = new BaseActionData(GetAction<BaseMoveAction>());
        card15BottomData1.Range = 4;

        card15.AddCardActionTop(card15TopData1);

        card15.AddCardActionBottom(card15BottomData1);
        card15.IsBurnedAfterUseTop = false;
        card15.IsBurnedAfterUseBottom = false;
        
        // Quietus
        // Top: Kill 1 enemy with stun
        // Bottom: Move 3, Add +2 attack this round
        HeroActionCard card16 = new HeroActionCard(this, "Quietus", 57, 16);
        BaseActionData card16TopData1 = new BaseActionData(GetAction<BaseAttackAction>());
        card16TopData1.AttackAction.Damage = 0;
        ExecuteWithStatusEffectCondition executeWithCondition16 = new();
        executeWithCondition16.AddEffect(EStatusEffect.Stunned);
        card16TopData1.AttackAction.AddBonusWithCondition(executeWithCondition16);

        BaseActionData card16BottomData1 = new BaseActionData(GetAction<BaseMoveAction>());
        card16BottomData1.Range = 3;
        BaseActionData card16BottomData2 = new BaseActionData(GetAction<SelfBuffAction>());
        CardBonusAttack cardBonusAttack16 = new();
        cardBonusAttack16.IsAppliedThisRoundOnly = true;
        cardBonusAttack16.RemainingCount = 10;
        cardBonusAttack16.AttackBonus = 2;
        card16BottomData2.BuffAction.AddCardBonusEffect(cardBonusAttack16);
        card16BottomData2.Range = 0;

        card16.AddCardActionTop(card16TopData1);
        card16.AddCardActionBottom(card16BottomData1);
        card16.AddCardActionBottom(card16BottomData2);
        card16.IsBurnedAfterUseTop = false;
        card16.IsBurnedAfterUseBottom = false;

        // Crippling Offensive
        // Top: Attack 6 Wound Stun Burned
        // Bottom: Move 3 Immobilized 1 enemy
        HeroActionCard card17 = new HeroActionCard(this, "Crippling Offensive", 33, 17);
        BaseActionData card17TopData1 = new BaseActionData(GetAction<BaseAttackAction>());
        card17TopData1.AttackAction.Damage = 6;
        card17TopData1.AddEffect(new BurnEffect());
        card17TopData1.AddEffect(new StunEffect());

        BaseActionData card17BottomData1 = new BaseActionData(GetAction<BaseMoveAction>());
        card17BottomData1.Range = 3;
        BaseActionData card17BottomData2 = new BaseActionData(GetAction<ImmobilizeAction>());
        card17BottomData2.Range = 1;

        card17.AddCardActionTop(card17TopData1);
        card17.AddCardActionBottom(card17BottomData1);
        card17.AddCardActionBottom(card17BottomData2);
        card17.IsBurnedAfterUseTop = true;
        card17.IsBurnedAfterUseBottom = false;

        // Defensive Tactics
        // Top: Attack 2 Range 3 Target 2 Immobilzed
        // Bottom: Retaliate 2 Shield 2
        HeroActionCard card18 = new HeroActionCard(this, "Defensive Tactics", 26, 18);
        BaseActionData card18TopData1 = new BaseActionData(GetAction<BaseAttackAction>());
        card18TopData1.AttackAction.Damage = 2;
        card18TopData1.TargetCount = 2;
        card18TopData1.Range = 3;
        card18TopData1.AddEffect(new ImmobilizeEffect());

        BaseActionData card18BottomData1 = new BaseActionData(GetAction<RetaliateAction>());
        card18BottomData1.Range = 0;
        card18BottomData1.BuffAction.RetaliateValue = 2;
        card18BottomData1.BuffAction.RetaliateRange = 1;
        BaseActionData card18BottomData2 = new BaseActionData(GetAction<ShieldAction>());
        card18BottomData2.Range = 0;
        card18BottomData2.BuffAction.ShieldValue = 2;

        card18.AddCardActionTop(card18TopData1);
        card18.AddCardActionBottom(card18BottomData1);
        card18.AddCardActionBottom(card18BottomData2);
        card18.IsBurnedAfterUseTop = false;
        card18.IsBurnedAfterUseBottom = false;

        // Frenzied Onslaught
        // Top: Move 2 Attack 2 Move 2 Attack 2
        // Bottom: Add +3 Attack if Disarmed, Immobilized, Stunned
        HeroActionCard card19 = new HeroActionCard(this, "Frenzied Onslaught", 41, 19);
        BaseActionData card19TopData1 = new BaseActionData(GetAction<BaseMoveAction>());
        card19TopData1.Range = 2;
        BaseActionData card19TopData2 = new BaseActionData(GetAction<BaseAttackAction>());
        card19TopData2.AttackAction.Damage = 2;
        BaseActionData card19TopData3 = new BaseActionData(GetAction<BaseMoveAction>());
        card19TopData3.Range = 2;
        BaseActionData card19TopData4 = new BaseActionData(GetAction<BaseAttackAction>());
        card19TopData4.AttackAction.Damage = 2;
        
        BaseActionData card19BottomData1 = new BaseActionData(GetAction<SelfBuffAction>());
        card19BottomData1.Range = 0;
        CardBonusAttackWithStatusEffectCondition cardBonusAttackWithCondition19 = new();
        cardBonusAttackWithCondition19.IsAppliedThisRoundOnly = true;
        cardBonusAttackWithCondition19.AttackBonus = 3;
        cardBonusAttackWithCondition19.RemainingCount = 99;
        cardBonusAttackWithCondition19.AddEffect(EStatusEffect.Stunned);
        cardBonusAttackWithCondition19.AddEffect(EStatusEffect.Disarmed);
        cardBonusAttackWithCondition19.AddEffect(EStatusEffect.Immobilized);
        card19BottomData1.BuffAction.AddCardBonusEffect(cardBonusAttackWithCondition19);

        card19.AddCardActionTop(card19TopData1);
        card19.AddCardActionTop(card19TopData2);
        card19.AddCardActionTop(card19TopData3);
        card19.AddCardActionTop(card19TopData4);
        card19.AddCardActionBottom(card19BottomData1);
        card19.IsBurnedAfterUseTop = false;
        card19.IsBurnedAfterUseBottom = false;

        // Selfish Retribution
        // Top: Move 1 Loot 2 Burned
        // Bottom: Move 3 Retaliate 2
        HeroActionCard card20 = new HeroActionCard(this, "Selfish Retribution", 26, 20);
        BaseActionData card20TopData1 = new BaseActionData(GetAction<BaseMoveAction>());
        card20TopData1.Range = 1;
        BaseActionData card20TopData2 = new BaseActionData(GetAction<LootAction>());
        card20TopData2.Range = 2;

        BaseActionData card20BottomData1 = new BaseActionData(GetAction<BaseMoveAction>());
        card20BottomData1.Range = 3;
        BaseActionData card20BottomData2 = new BaseActionData(GetAction<RetaliateAction>());
        card20BottomData2.Range = 0;
        card20BottomData2.BuffAction.RetaliateValue = 2;
        card20BottomData2.BuffAction.RetaliateRange = 1;

        card20.AddCardActionTop(card20TopData1);
        card20.AddCardActionTop(card20TopData2);
        card20.AddCardActionBottom(card20BottomData1);
        card20.AddCardActionBottom(card20BottomData2);
        card20.IsBurnedAfterUseTop = true;
        card20.IsBurnedAfterUseBottom = false;

        // Face Your End
        // Top: Attack 3 Range 4 Target 3
        // Bottom: Kill 1 adjacent enemy Burned
        HeroActionCard card21 = new HeroActionCard(this, "Face Your End", 63, 21);
        BaseActionData card21TopData1 = new BaseActionData(GetAction<BaseAttackAction>());
        card21TopData1.Range = 4;
        card21TopData1.AttackAction.Damage = 3;
        card21TopData1.TargetCount = 3;

        BaseActionData card21BottomData1 = new BaseActionData(GetAction<BaseAttackAction>());
        card21BottomData1.AttackAction.IsInstantKill = true;


        card21.AddCardActionTop(card21TopData1);
        card21.AddCardActionBottom(card21BottomData1);
        card21.IsBurnedAfterUseTop = false;
        card21.IsBurnedAfterUseBottom = true;

        // King Of The Hill
        // Top: Attack 6 Target all adjacent enemies
        // Bottom: Heal 5
        HeroActionCard card22 = new HeroActionCard(this, "King Of The Hill", 63, 22);
        BaseActionData card22TopData1 = new BaseActionData(GetAction<RadiusAttackAction>());
        card22TopData1.Range = 1;
        card22TopData1.AttackAction.Damage = 6;

        BaseActionData card22BottomData1 = new BaseActionData(GetAction<HealAction>());
        card22BottomData1.BuffAction.HealValue = 5;
        card22BottomData1.Range = 0;

        card22.AddCardActionTop(card22TopData1);
        card22.AddCardActionBottom(card22BottomData1);
        card22.IsBurnedAfterUseTop = true;
        card22.IsBurnedAfterUseBottom = false;

        actionCardSystem.AddCard(card1);
        actionCardSystem.AddCard(card2);
        actionCardSystem.AddCard(card3);
        actionCardSystem.AddCard(card4);
        actionCardSystem.AddCard(card5);
        actionCardSystem.AddCard(card6);
        actionCardSystem.AddCard(card7);
        actionCardSystem.AddCard(card8);
        actionCardSystem.AddCard(card9);
        actionCardSystem.AddCard(card10);
        actionCardSystem.AddCard(card11);
        actionCardSystem.AddCard(card12);
        actionCardSystem.AddCard(card13);
        actionCardSystem.AddCard(card14);
        actionCardSystem.AddCard(card15);
        actionCardSystem.AddCard(card16);
        actionCardSystem.AddCard(card17);
        actionCardSystem.AddCard(card18);
        actionCardSystem.AddCard(card19);
        actionCardSystem.AddCard(card20);
        actionCardSystem.AddCard(card21);
        actionCardSystem.AddCard(card22);
    }
}