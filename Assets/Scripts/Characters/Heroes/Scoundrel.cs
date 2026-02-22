public class Scoundrel : BaseHeroCharacter
{
    protected override void Awake()
    {
        base.Awake();
        InitActionCards();
    }

    private void InitActionCards()
    {
        // Throwing Knivies
        // Top: Attack 2 Range 3 Target 2
        // Bottom: Loot 2 Burned
        HeroActionCard card1 = new HeroActionCard(this, "Throwing Knivies", 10, 1);
        BaseActionData card1TopData1 = new BaseActionData(GetAction<BaseAttackAction>());
        card1TopData1.AttackAction.Damage = 2;
        card1TopData1.Range = 3;
        card1TopData1.TargetCount = 2;
        card1TopData1.AddEffect(new PoisonEffect());

        BaseActionData card1BottomData2 = new BaseActionData(GetAction<LootAction>());
        card1BottomData2.Range = 2;

        card1.AddCardActionTop(card1TopData1);
        // card1.AddCardActionBottom(card1BottomData1);
        card1.AddCardActionBottom(card1BottomData2);
        card1.IsBurnedAfterUseTop = false;
        card1.IsBurnedAfterUseBottom = true;

        // Venom Shiv
        // Top: Attack 3 Poisoned
        // Bottom: Move 5 
        HeroActionCard card2 = new HeroActionCard(this, "Venom Shiv", 60, 2);
        BaseActionData card2TopData1 = new BaseActionData(GetAction<BaseAttackAction>());
        card2TopData1.AttackAction.Damage = 3;
        card2TopData1.AddEffect(new PoisonEffect());
        BaseActionData card2BottomData1 = new BaseActionData(GetAction<BaseMoveAction>());
        card2BottomData1.Range = 5;

        card2.AddCardActionTop(card2TopData1);
        card2.AddCardActionBottom(card2BottomData1);
        card2.IsBurnedAfterUseTop = false;
        card2.IsBurnedAfterUseBottom = false;

        // Flanking Strike
        // Top: Attack 3, if adjacent to ally -> +2 attack
        // Bottom: Move 5
        HeroActionCard card3 = new HeroActionCard(this, "Flanking Strike", 4, 3);
        BaseActionData card3TopData1 = new BaseActionData(GetAction<BaseAttackAction>());
        card3TopData1.AttackAction.Damage = 3;
        BonusAttackIfAllyNearTargetEffect bonusAttackIfAllyNearbyEffect3 = new();
        bonusAttackIfAllyNearbyEffect3.BonusAttack = 2;
        card3TopData1.AttackAction.AddBonusWithCondition(bonusAttackIfAllyNearbyEffect3);

        BaseActionData card3BottomData1 = new BaseActionData(GetAction<BaseMoveAction>());
        card3BottomData1.Range = 5;

        card3.AddCardActionTop(card3TopData1);
        // card1.AddCardActionBottom(card1BottomData1);
        card3.AddCardActionBottom(card3BottomData1);
        card3.IsBurnedAfterUseTop = false;
        card3.IsBurnedAfterUseBottom = false;

        actionCardSystem.AddCard(card1);
        actionCardSystem.AddCard(card2);
        actionCardSystem.AddCard(card3);

        // Open Wound
        // Top: Attack 4, if adjacent to ally -> Burn
        // Bottom: Move 5
        HeroActionCard card4 = new HeroActionCard(this, "Open Wound", 11, 4);
        BaseActionData card4TopData1 = new BaseActionData(GetAction<BaseAttackAction>());
        card4TopData1.AttackAction.Damage = 4;
        BonusAttackIfAllyNearTargetEffect bonusAttackIfAllyNearbyEffect4 = new();
        bonusAttackIfAllyNearbyEffect4.AddEffect(new BurnEffect());
        card4TopData1.AttackAction.AddBonusWithCondition(bonusAttackIfAllyNearbyEffect4);

        BaseActionData card4BottomData1 = new BaseActionData(GetAction<BaseMoveAction>());
        card4BottomData1.Range = 5;

        card4.AddCardActionTop(card4TopData1);
        card4.AddCardActionBottom(card4BottomData1);
        card4.IsBurnedAfterUseTop = false;
        card4.IsBurnedAfterUseBottom = false;

        // Backstab
        // Top: Attack 3, if adjacent to ally -> +2 attack, if standing alone -> +2 attack
        // Bottom: Move 6
        HeroActionCard card5 = new HeroActionCard(this, "Backstab", 6, 5);
        BaseActionData card5TopData1 = new BaseActionData(GetAction<BaseAttackAction>());
        card5TopData1.AttackAction.Damage = 3;
        BonusAttackIfAllyNearTargetEffect bonusAttackIfAllyNearbyEffect5 = new();
        bonusAttackIfAllyNearbyEffect5.BonusAttack = 2;
        BonusAttackIfTargetAloneEffect bonusAttackIfTargetAloneEffect5 = new();
        bonusAttackIfTargetAloneEffect5.BonusAttack = 2;
        card5TopData1.AttackAction.AddBonusWithCondition(bonusAttackIfAllyNearbyEffect5);
        card5TopData1.AttackAction.AddBonusWithCondition(bonusAttackIfTargetAloneEffect5);

        BaseActionData card5BottomData1 = new BaseActionData(GetAction<BaseMoveAction>());
        card5BottomData1.Range = 6;

        card5.AddCardActionTop(card5TopData1);
        // card1.AddCardActionBottom(card1BottomData1);
        card5.AddCardActionBottom(card5BottomData1);
        card5.IsBurnedAfterUseTop = true;
        card5.IsBurnedAfterUseBottom = false;

        // Smoke Bomb
        // Top: Invisible Self
        // Bottom: Next source of damage this round suffer no damage
        HeroActionCard card6 = new HeroActionCard(this, "Smoke Bomb", 12, 6);
        BaseActionData card6TopData1 = new BaseActionData(GetAction<InvisibleAction>());
        card6TopData1.Range = 0;
        card6TopData1.AddEffect(new InvisibleEffect());
        BaseActionData card6TopData2 = new BaseActionData(GetAction<SelfBuffAction>());
        card6TopData2.Range = 0;
        CardBonusAttack cardBonusAttack6 = new();
        cardBonusAttack6.IsDoubleAttackValue = true;
        cardBonusAttack6.RemainingCount = 1;
        card6TopData2.BuffAction.AddCardBonusEffect(cardBonusAttack6);

        BaseActionData card6BottomData1 = new BaseActionData(GetAction<SelfBuffAction>());
        CardBonusDefense cardBonusDefense6 = new();
        cardBonusDefense6.IsNegateAllDamage = true;
        cardBonusDefense6.IsAppliedThisRoundOnly = true;
        cardBonusDefense6.RemainingCount = 1;
        card6BottomData1.BuffAction.AddCardBonusEffect(cardBonusDefense6);
        card6BottomData1.Range = 0;

        card6.AddCardActionTop(card6TopData1);
        card6.AddCardActionTop(card6TopData2);
        card6.AddCardActionBottom(card6BottomData1);
        card6.IsBurnedAfterUseTop = true;
        card6.IsBurnedAfterUseBottom = false;

        // Thief's Knack
        // Top: Disarm 1 adjacent trap
        // Bottom: Attack 3
        HeroActionCard card7 = new HeroActionCard(this, "Thief's Knack", 23, 7);
        BaseActionData card7TopData1 = new BaseActionData(GetAction<DisarmTrapAction>());
        card7TopData1.Range = 1;

        BaseActionData card7BottomData1 = new BaseActionData(GetAction<BaseAttackAction>());
        card7BottomData1.Range = 1;
        card7BottomData1.AttackAction.Damage = 3;

        card7.AddCardActionTop(card7TopData1);
        // card1.AddCardActionBottom(card1BottomData1);
        card7.AddCardActionBottom(card7BottomData1);
        card7.IsBurnedAfterUseTop = false;
        card7.IsBurnedAfterUseBottom = false;

        // Special Mixture
        // Top: Heal 3 Self
        // Bottom: Move 3 Poison 1 Adjacent Enemy
        HeroActionCard card8 = new HeroActionCard(this, "Special Mixture", 33, 8);
        BaseActionData card8TopData1 = new BaseActionData(GetAction<HealAction>());
        card8TopData1.BuffAction.HealValue = 3;
        card8TopData1.Range = 0;

        BaseActionData card8BottomData1 = new BaseActionData(GetAction<BaseMoveAction>());
        card8BottomData1.Range = 3;
        BaseActionData card8BottomData2 = new BaseActionData(GetAction<PoisonAction>());
        card8BottomData2.Range = 1;

        card8.AddCardActionTop(card8TopData1);
        // card1.AddCardActionBottom(card1BottomData1);
        card8.AddCardActionBottom(card8BottomData1);
        card8.AddCardActionBottom(card8BottomData2);
        card8.IsBurnedAfterUseTop = false;
        card8.IsBurnedAfterUseBottom = false;

        // Duelist's Advance
        // Top: Move 3 Attack 3
        // Bottom: Add +3 Attack targeting alone enemies this round
        HeroActionCard card9 = new HeroActionCard(this, "Duelist's Advance", 16, 9);
        BaseActionData card9TopData1 = new BaseActionData(GetAction<BaseMoveAction>());
        card9TopData1.Range = 3;
        BaseActionData card9TopData2 = new BaseActionData(GetAction<BaseAttackAction>());
        card9TopData2.AttackAction.Damage = 3;

        BaseActionData card9BottomData1 = new BaseActionData(GetAction<SelfBuffAction>());
        card9BottomData1.Range = 0;
        CardBonusAttackIfTargetAlone cardBonusAttackIfTargetAlone9 = new();
        cardBonusAttackIfTargetAlone9.AttackBonus = 3;
        cardBonusAttackIfTargetAlone9.IsAppliedThisRoundOnly = true;
        cardBonusAttackIfTargetAlone9.RemainingCount = 10;
        card9BottomData1.BuffAction.AddCardBonusEffect(cardBonusAttackIfTargetAlone9);

        card9.AddCardActionTop(card9TopData1);
        card9.AddCardActionTop(card9TopData2);
        // card1.AddCardActionBottom(card1BottomData1);
        card9.AddCardActionBottom(card9BottomData1);
        card9.IsBurnedAfterUseTop = false;
        card9.IsBurnedAfterUseBottom = false;

        // Hidden Daggers
        // Top: Attack 4 Range 3 Target 2 Burned
        // Bottom: Invisible 
        HeroActionCard card10 = new HeroActionCard(this, "Hidden Daggers", 85, 10);
        BaseActionData card10TopData1 = new BaseActionData(GetAction<BaseAttackAction>());
        card10TopData1.AttackAction.Damage = 4;
        card10TopData1.Range = 3;
        card10TopData1.TargetCount = 2;

        BaseActionData card10BottomData1 = new BaseActionData(GetAction<InvisibleAction>());
        card10BottomData1.Range = 0;

        card10.AddCardActionTop(card10TopData1);
        // card1.AddCardActionBottom(card1BottomData1);
        card10.AddCardActionBottom(card10BottomData1);
        card10.IsBurnedAfterUseTop = true;
        card10.IsBurnedAfterUseBottom = false;

        // Flurry of Blades
        // Top: Attack 2 Range 3 Target 3
        // Bottom: Move 4, Strengthen Self
        HeroActionCard card11 = new HeroActionCard(this, "Flurry of Blades", 3, 11);
        BaseActionData card11TopData1 = new BaseActionData(GetAction<BaseAttackAction>());
        card11TopData1.AttackAction.Damage = 2;
        card11TopData1.Range = 3;
        card11TopData1.TargetCount = 3;

        BaseActionData card11BottomData1 = new BaseActionData(GetAction<BaseMoveAction>());
        card11BottomData1.Range = 3;
        BaseActionData card11BottomData2 = new BaseActionData(GetAction<StrengthenAction>());
        card11BottomData2.Range = 0;

        card11.AddCardActionTop(card11TopData1);
        // card1.AddCardActionBottom(card1BottomData1);
        card11.AddCardActionBottom(card11BottomData1);
        card11.AddCardActionBottom(card11BottomData2);
        card11.IsBurnedAfterUseTop = false;
        card11.IsBurnedAfterUseBottom = false;

        // Gruesome Advantage
        // Top: Attack 3, if adjacent to ally -> +2 attack, if standing alone -> +2 attack
        // Bottom: Move 7
        HeroActionCard card12 = new HeroActionCard(this, "Gruesome Advantage", 62, 12);
        BaseActionData card12TopData1 = new BaseActionData(GetAction<BaseAttackAction>());
        card12TopData1.AttackAction.Damage = 3;
        BonusAttackIfAllyNearTargetEffect bonusAttackIfAllyNearbyEffect12 = new();
        bonusAttackIfAllyNearbyEffect12.BonusAttack = 3;
        BonusAttackIfTargetAloneEffect bonusAttackIfTargetAloneEffect12 = new();
        bonusAttackIfTargetAloneEffect12.BonusAttack = 3;
        card12TopData1.AttackAction.AddBonusWithCondition(bonusAttackIfAllyNearbyEffect12);
        card12TopData1.AttackAction.AddBonusWithCondition(bonusAttackIfTargetAloneEffect12);

        BaseActionData card12BottomData1 = new BaseActionData(GetAction<BaseMoveAction>());
        card12BottomData1.Range = 7;

        card12.AddCardActionTop(card12TopData1);
        // card1.AddCardActionBottom(card1BottomData1);
        card12.AddCardActionBottom(card12BottomData1);
        card12.IsBurnedAfterUseTop = true;
        card12.IsBurnedAfterUseBottom = false;

        // Cull the Weak
        // Top: Attack 4, if adjacent to ally -> +2 attack
        // Bottom: On next 6 attacks, +2 Attack if enemy has Disarmed, Stunned, Immobilzed
        HeroActionCard card13 = new HeroActionCard(this, "Cull the Weak", 16, 13);
        BaseActionData card13TopData1 = new BaseActionData(GetAction<BaseAttackAction>());
        card13TopData1.AttackAction.Damage = 4;
        BonusAttackIfAllyNearTargetEffect bonusAttackIfAllyNearbyEffect13 = new();
        bonusAttackIfAllyNearbyEffect13.BonusAttack = 2;
        card13TopData1.AttackAction.AddBonusWithCondition(bonusAttackIfAllyNearbyEffect13);

        BaseActionData card13BottomData1 = new BaseActionData(GetAction<SelfBuffAction>());
        card13BottomData1.Range = 0;
        CardBonusAttackWithStatusEffectCondition cardBonusAttackWithCondition13 = new();
        cardBonusAttackWithCondition13.RemainingCount = 6;
        cardBonusAttackWithCondition13.AttackBonus = 2;
        cardBonusAttackWithCondition13.AddEffect(EStatusEffect.Stunned);
        cardBonusAttackWithCondition13.AddEffect(EStatusEffect.Disarmed);
        cardBonusAttackWithCondition13.AddEffect(EStatusEffect.Immobilized);
        card13BottomData1.BuffAction.AddCardBonusEffect(cardBonusAttackWithCondition13);

        card13.AddCardActionTop(card13TopData1);
        // card1.AddCardActionBottom(card1BottomData1);
        card13.AddCardActionBottom(card13BottomData1);
        card13.IsBurnedAfterUseTop = false;
        card13.IsBurnedAfterUseBottom = true;
        card13.IsOnGoingEffectBottom = true;

        // Visage of the Inevitable
        // Top: Kill one adjacent enemy if alone and near ally
        // Bottom: Move 2, Poison all adjacent enemies
        HeroActionCard card14 = new HeroActionCard(this, "Visage of the Inevitable", 88, 14);
        BaseActionData card14TopData1 = new BaseActionData(GetAction<BaseAttackAction>());
        card14TopData1.AttackAction.Damage = 0;
        ExecuteWithSpecialCondition executeWithSpecialCondition14 = new();
        card14TopData1.AttackAction.AddBonusWithCondition(executeWithSpecialCondition14);

        BaseActionData card14BottomData1 = new BaseActionData(GetAction<BaseMoveAction>());
        card14BottomData1.Range = 2;
        BaseActionData card14BottomData2 = new BaseActionData(GetAction<PoisonAction>());
        card14BottomData2.Range = 1;
        card14BottomData2.DebuffAction.IsRadius = true;
        

        card14.AddCardActionTop(card14TopData1);
        // card1.AddCardActionBottom(card1BottomData1);
        card14.AddCardActionBottom(card14BottomData1);
        card14.IsBurnedAfterUseTop = false;
        card14.IsBurnedAfterUseBottom = true;
        card14.IsOnGoingEffectBottom = true;

        // Burning Oil
        // Top: Attack 4 Range 3 Wound
        // Bottom: Loot 2
        HeroActionCard card15 = new HeroActionCard(this, "Burning Oil", 95, 15);
        BaseActionData card15TopData1 = new BaseActionData(GetAction<BaseAttackAction>());
        card15TopData1.Range = 3;
        card15TopData1.AttackAction.Damage = 4;
        card15TopData1.AddEffect(new BurnEffect());

        BaseActionData card15BottomData1 = new BaseActionData(GetAction<LootAction>());
        card15BottomData1.Range = 2;
        
        card15.AddCardActionTop(card15TopData1);
        card15.AddCardActionBottom(card15BottomData1);
        card15.IsBurnedAfterUseTop = false;
        card15.IsBurnedAfterUseBottom = false;

        // Crippling Poison
        // Top: Add +2 Attack to all enemies with Poison
        // Bottom: Attack 2 Poison Immobilze
        HeroActionCard card16 = new HeroActionCard(this, "Crippling Poison", 30, 16);
        BaseActionData card16TopData1 = new BaseActionData(GetAction<SelfBuffAction>());
        card16TopData1.Range = 0;
        CardBonusAttackWithStatusEffectCondition cardBonusAttackWithStatusEffectCondition16 = new();
        cardBonusAttackWithStatusEffectCondition16.IsOnGoingEffect = true;
        cardBonusAttackWithStatusEffectCondition16.AddEffect(EStatusEffect.Poisoned);
        cardBonusAttackWithStatusEffectCondition16.AttackBonus = 2;
        card16TopData1.BuffAction.AddCardBonusEffect(cardBonusAttackWithStatusEffectCondition16);

        BaseActionData card16BottomData1 = new BaseActionData(GetAction<BaseAttackAction>());
        card16BottomData1.AttackAction.Damage = 2;
        card16BottomData1.AddEffect(new PoisonEffect());
        card16BottomData1.AddEffect(new ImmobilizeEffect());
        
        card16.AddCardActionTop(card16TopData1);
        card16.AddCardActionBottom(card16BottomData1);
        card16.IsBurnedAfterUseTop = false;
        card16.IsOnGoingEffectTop = true;
        card16.IsBurnedAfterUseBottom = false;

        // Pain's End
        // Top: Heal 8 Burned
        // Bottom: Move 3, Kill one adjacent enemy whose HP is < 3
        HeroActionCard card17 = new HeroActionCard(this, "Pain's End", 38, 17);
        BaseActionData card17TopData1 = new BaseActionData(GetAction<HealAction>());
        card17TopData1.Range = 0;
        card17TopData1.BuffAction.HealValue = 8;

        BaseActionData card17BottomData1 = new BaseActionData(GetAction<BaseMoveAction>());
        card17BottomData1.Range = 3;
        BaseActionData card17BottomData2 = new BaseActionData(GetAction<BaseAttackAction>());
        card17BottomData2.AttackAction.Damage = 0;
        ExecuteWithHPCondition executeWithHPCondition17 = new();
        executeWithHPCondition17.hpCondition = 95;
        card17BottomData2.AttackAction.AddBonusWithCondition(executeWithHPCondition17);
        
        card17.AddCardActionTop(card17TopData1);
        card17.AddCardActionBottom(card17BottomData1);
        card17.AddCardActionBottom(card17BottomData2);
        card17.IsBurnedAfterUseTop = true;
        card17.IsBurnedAfterUseBottom = false;

        // Stilleto Storm
        // Top: Attack 2 Range 3 Target 4
        // Bottom: Move 4, Retaliate 1 Self
        HeroActionCard card18 = new HeroActionCard(this, "Stilleto Storm", 80, 18);
        BaseActionData card18TopData1 = new BaseActionData(GetAction<BaseAttackAction>());
        card18TopData1.AttackAction.Damage = 2;
        card18TopData1.Range = 3;
        card18TopData1.TargetCount = 4;

        BaseActionData card18BottomData1 = new BaseActionData(GetAction<BaseMoveAction>());
        card18BottomData1.Range = 3;
        BaseActionData card18BottomData2 = new BaseActionData(GetAction<RetaliateAction>());
        card18BottomData2.Range = 0;
        card18BottomData2.BuffAction.RetaliateValue = 1;

        card18.AddCardActionTop(card18TopData1);
        // card1.AddCardActionBottom(card1BottomData1);
        card18.AddCardActionBottom(card18BottomData1);
        card18.AddCardActionBottom(card18BottomData2);
        card18.IsBurnedAfterUseTop = false;
        card18.IsBurnedAfterUseBottom = false;

        // Watch It Burn
        // Top: Add Wound and Poison to all attacks
        // Bottom: Move 5, Wound all adjacent enemies
        HeroActionCard card19 = new HeroActionCard(this, "Watch It Burn", 98, 19);
        BaseActionData card19TopData1 = new BaseActionData(GetAction<SelfBuffAction>());
        card19TopData1.Range = 0;
        CardBonusStatusEffect cardBonusStatusEffect19 = new();
        cardBonusStatusEffect19.IsOnGoingEffect = true;
        cardBonusStatusEffect19.AddEffect(new BurnEffect());
        cardBonusStatusEffect19.AddEffect(new PoisonEffect());
        card19TopData1.BuffAction.AddCardBonusEffect(cardBonusStatusEffect19);

        BaseActionData card19BottomData1 = new BaseActionData(GetAction<BaseMoveAction>());
        card19BottomData1.Range = 5;
        BaseActionData card19BottomData2 = new BaseActionData(GetAction<BurnAction>());
        card19BottomData2.DebuffAction.IsRadius = true;
        
        card19.AddCardActionTop(card19TopData1);
        card19.AddCardActionBottom(card19BottomData1);
        card19.IsBurnedAfterUseTop = true;
        card19.IsOnGoingEffectTop = true;
        card19.IsBurnedAfterUseBottom = false;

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
    }
}