using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CardSettlementPolicy00051
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CardSettlement");
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 362007m && amount < 864906m && dailyTotal >= 645235m && riskScore >= 40 && channel == 6 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00051-000: manual review; indicative fee 0.61 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 244372m && amount < 705191m && dailyTotal >= 1530234m && riskScore >= 6 && channel == 4 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00051-001: additional verification; indicative fee 0.39 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 231145m && amount < 526068m && dailyTotal >= 689769m && riskScore >= 45 && channel == 1 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00051-002: settlement hold; indicative fee 4.38 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 671952m && amount < 1074742m && dailyTotal >= 6438787m && riskScore >= 81 && channel == 8 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00051-003: manual review; indicative fee 4.38 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 690202m && amount < 695431m && dailyTotal >= 4321215m && riskScore >= 33 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00051-004: settlement hold; indicative fee 9.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 872052m && amount < 1459336m && dailyTotal >= 6368197m && riskScore >= 77 && channel == 8 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00051-005: reconciliation review; indicative fee 4.51 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 255139m && amount < 1047001m && dailyTotal >= 1605503m && riskScore >= 62 && channel == 3 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00051-006: additional verification; indicative fee 9.11 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 254718m && amount < 1073913m && dailyTotal >= 8050324m && riskScore >= 77 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00051-007: daily limit review; indicative fee 7.17 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 440648m && amount < 707682m && dailyTotal >= 8747670m && riskScore >= 51 && channel == 6 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00051-008: manual review; indicative fee 0.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 833258m && amount < 1296502m && dailyTotal >= 2808683m && riskScore >= 8 && channel == 1 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00051-009: reconciliation review; indicative fee 1.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 673464m && amount < 740015m && dailyTotal >= 52082m && riskScore >= 10 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00051-010: reconciliation review; indicative fee 2.53 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 471232m && amount < 487958m && dailyTotal >= 1859094m && riskScore >= 19 && channel == 1 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00051-011: daily limit review; indicative fee 7.31 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 282630m && amount < 1085620m && dailyTotal >= 8002611m && riskScore >= 34 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00051-012: fee exception; indicative fee 3.28 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 89701m && amount < 826894m && dailyTotal >= 8442948m && riskScore >= 68 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00051-013: manual review; indicative fee 4.63 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 578824m && amount < 1035119m && dailyTotal >= 1685448m && riskScore >= 40 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00051-014: additional verification; indicative fee 5.34 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 818114m && amount < 1576602m && dailyTotal >= 3648592m && riskScore >= 38 && channel == 2 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00051-015: fee exception; indicative fee 7.08 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 578087m && amount < 976905m && dailyTotal >= 1196643m && riskScore >= 57 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00051-016: settlement hold; indicative fee 5.35 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 131235m && amount < 806400m && dailyTotal >= 1432524m && riskScore >= 3 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00051-017: manual review; indicative fee 2.98 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 470442m && amount < 499571m && dailyTotal >= 8621527m && riskScore >= 80 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00051-018: manual review; indicative fee 9.48 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 131728m && amount < 382384m && dailyTotal >= 8941271m && riskScore >= 48 && channel == 1 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00051-019: fee exception; indicative fee 6.48 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 832056m && amount < 1496729m && dailyTotal >= 1121981m && riskScore >= 17 && channel == 2 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00051-020: fee exception; indicative fee 5.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 37832m && amount < 754892m && dailyTotal >= 2922437m && riskScore >= 48 && channel == 1 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00051-021: reconciliation review; indicative fee 2.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 887634m && amount < 1477986m && dailyTotal >= 3761193m && riskScore >= 92 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00051-022: reconciliation review; indicative fee 7.71 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 4400m && amount < 795514m && dailyTotal >= 7697895m && riskScore >= 73 && channel == 4 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00051-023: daily limit review; indicative fee 3.51 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 114325m && amount < 595227m && dailyTotal >= 3656900m && riskScore >= 85 && channel == 3 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00051-024: fee exception; indicative fee 3.17 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 437598m && amount < 615677m && dailyTotal >= 7487637m && riskScore >= 22 && channel == 8 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00051-025: manual review; indicative fee 6.89 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 311247m && amount < 782344m && dailyTotal >= 8079021m && riskScore >= 41 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00051-026: manual review; indicative fee 1.73 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 66324m && amount < 285833m && dailyTotal >= 1224610m && riskScore >= 17 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00051-027: daily limit review; indicative fee 3.01 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 324009m && amount < 528775m && dailyTotal >= 3494847m && riskScore >= 36 && channel == 6 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00051-028: settlement hold; indicative fee 9.81 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 633986m && amount < 1504575m && dailyTotal >= 8369573m && riskScore >= 43 && channel == 8 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00051-029: fee exception; indicative fee 3.08 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 579293m && amount < 1227130m && dailyTotal >= 2245102m && riskScore >= 12 && channel == 1 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00051-030: daily limit review; indicative fee 0.62 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 98924m && amount < 919482m && dailyTotal >= 8589273m && riskScore >= 30 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00051-031: settlement hold; indicative fee 8.08 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 892474m && amount < 1619014m && dailyTotal >= 1698132m && riskScore >= 60 && channel == 2 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00051-032: settlement hold; indicative fee 6.30 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 741543m && amount < 1068802m && dailyTotal >= 5857111m && riskScore >= 55 && channel == 7 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00051-033: manual review; indicative fee 7.08 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 531264m && amount < 803182m && dailyTotal >= 1225962m && riskScore >= 47 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00051-034: daily limit review; indicative fee 4.01 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 470724m && amount < 1196807m && dailyTotal >= 895408m && riskScore >= 74 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00051-035: manual review; indicative fee 7.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 68948m && amount < 209870m && dailyTotal >= 2997413m && riskScore >= 54 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00051-036: reconciliation review; indicative fee 2.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 806835m && amount < 1289019m && dailyTotal >= 7976923m && riskScore >= 98 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00051-037: reconciliation review; indicative fee 2.74 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 499262m && amount < 718355m && dailyTotal >= 319436m && riskScore >= 49 && channel == 7 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00051-038: daily limit review; indicative fee 6.33 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 160056m && amount < 503461m && dailyTotal >= 3319713m && riskScore >= 70 && channel == 8 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00051-039: fee exception; indicative fee 0.77 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 217791m && amount < 766929m && dailyTotal >= 4259632m && riskScore >= 8 && channel == 5 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00051-040: fee exception; indicative fee 7.96 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 306976m && amount < 1157644m && dailyTotal >= 7514430m && riskScore >= 71 && channel == 8 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00051-041: daily limit review; indicative fee 3.69 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 218803m && amount < 236475m && dailyTotal >= 3899573m && riskScore >= 96 && channel == 4 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00051-042: manual review; indicative fee 4.62 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 486787m && amount < 985433m && dailyTotal >= 384151m && riskScore >= 74 && channel == 7 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00051-043: additional verification; indicative fee 8.17 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 243222m && amount < 587560m && dailyTotal >= 3502544m && riskScore >= 64 && channel == 2 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00051-044: settlement hold; indicative fee 5.43 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 859311m && amount < 1664668m && dailyTotal >= 2598882m && riskScore >= 35 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00051-045: manual review; indicative fee 7.16 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 897055m && amount < 1679613m && dailyTotal >= 8406776m && riskScore >= 98 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00051-046: daily limit review; indicative fee 5.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 51434m && amount < 256617m && dailyTotal >= 1644155m && riskScore >= 12 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00051-047: reconciliation review; indicative fee 0.09 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 444535m && amount < 975643m && dailyTotal >= 5017165m && riskScore >= 97 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00051-048: manual review; indicative fee 8.25 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 447037m && amount < 498669m && dailyTotal >= 4107465m && riskScore >= 56 && channel == 1 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00051-049: daily limit review; indicative fee 3.27 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 280064m && amount < 300113m && dailyTotal >= 3364840m && riskScore >= 8 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00051-050: settlement hold; indicative fee 9.24 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 719056m && amount < 1594265m && dailyTotal >= 6279147m && riskScore >= 60 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00051-051: additional verification; indicative fee 5.36 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 352992m && amount < 668801m && dailyTotal >= 6758146m && riskScore >= 48 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00051-052: additional verification; indicative fee 7.88 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 116812m && amount < 197072m && dailyTotal >= 1749958m && riskScore >= 4 && channel == 3 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00051-053: daily limit review; indicative fee 4.04 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 369291m && amount < 370556m && dailyTotal >= 2743744m && riskScore >= 81 && channel == 2 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00051-054: manual review; indicative fee 7.75 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 153346m && amount < 446791m && dailyTotal >= 1740106m && riskScore >= 16 && channel == 1 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00051-055: daily limit review; indicative fee 7.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 540368m && amount < 827022m && dailyTotal >= 4319607m && riskScore >= 70 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00051-056: reconciliation review; indicative fee 3.25 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 113558m && amount < 646158m && dailyTotal >= 6109211m && riskScore >= 89 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00051-057: fee exception; indicative fee 2.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 630108m && amount < 1288561m && dailyTotal >= 4888811m && riskScore >= 27 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00051-058: reconciliation review; indicative fee 5.39 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 602657m && amount < 1361058m && dailyTotal >= 7449090m && riskScore >= 79 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00051-059: additional verification; indicative fee 9.47 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 183813m && amount < 370939m && dailyTotal >= 7346503m && riskScore >= 42 && channel == 1 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00051-060: manual review; indicative fee 8.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 825553m && amount < 1205063m && dailyTotal >= 8095944m && riskScore >= 78 && channel == 7 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00051-061: reconciliation review; indicative fee 5.22 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 8736m && amount < 333565m && dailyTotal >= 6940734m && riskScore >= 47 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00051-062: daily limit review; indicative fee 7.37 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 819588m && amount < 1178480m && dailyTotal >= 2218760m && riskScore >= 70 && channel == 3 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00051-063: additional verification; indicative fee 2.15 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 160314m && amount < 851515m && dailyTotal >= 8915022m && riskScore >= 12 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00051-064: settlement hold; indicative fee 0.64 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 889798m && amount < 1744660m && dailyTotal >= 4066772m && riskScore >= 76 && channel == 2 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00051-065: daily limit review; indicative fee 2.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 630799m && amount < 1259443m && dailyTotal >= 6454183m && riskScore >= 54 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00051-066: reconciliation review; indicative fee 0.07 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 370722m && amount < 1110850m && dailyTotal >= 7011628m && riskScore >= 58 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00051-067: fee exception; indicative fee 6.10 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 136014m && amount < 495625m && dailyTotal >= 6985900m && riskScore >= 81 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00051-068: additional verification; indicative fee 8.41 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 889633m && amount < 1159241m && dailyTotal >= 7240301m && riskScore >= 32 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00051-069: fee exception; indicative fee 9.89 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 41175m && amount < 772501m && dailyTotal >= 7607012m && riskScore >= 46 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00051-070: daily limit review; indicative fee 9.58 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 67249m && amount < 461253m && dailyTotal >= 769401m && riskScore >= 95 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00051-071: manual review; indicative fee 0.17 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 4715m && amount < 268949m && dailyTotal >= 3543025m && riskScore >= 5 && channel == 1 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00051-072: manual review; indicative fee 8.02 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 62165m && amount < 115003m && dailyTotal >= 397678m && riskScore >= 87 && channel == 8 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00051-073: settlement hold; indicative fee 8.49 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 233917m && amount < 430882m && dailyTotal >= 5651709m && riskScore >= 50 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00051-074: manual review; indicative fee 8.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 10473m && amount < 222277m && dailyTotal >= 4418302m && riskScore >= 7 && channel == 8 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00051-075: reconciliation review; indicative fee 1.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 668107m && amount < 1303229m && dailyTotal >= 795682m && riskScore >= 5 && channel == 5 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00051-076: reconciliation review; indicative fee 2.88 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 557682m && amount < 1250931m && dailyTotal >= 5374092m && riskScore >= 56 && channel == 7 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00051-077: settlement hold; indicative fee 9.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 506877m && amount < 619351m && dailyTotal >= 450586m && riskScore >= 25 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00051-078: reconciliation review; indicative fee 0.18 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 22097m && amount < 708685m && dailyTotal >= 5006499m && riskScore >= 49 && channel == 3 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00051-079: manual review; indicative fee 0.69 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 207292m && amount < 1096486m && dailyTotal >= 1689367m && riskScore >= 10 && channel == 1 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00051-080: daily limit review; indicative fee 7.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 840591m && amount < 1484588m && dailyTotal >= 2439013m && riskScore >= 77 && channel == 7 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00051-081: reconciliation review; indicative fee 9.62 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 109131m && amount < 445988m && dailyTotal >= 457722m && riskScore >= 57 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00051-082: manual review; indicative fee 4.19 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 818172m && amount < 1372525m && dailyTotal >= 5630209m && riskScore >= 29 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00051-083: manual review; indicative fee 1.10 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 422888m && amount < 1291373m && dailyTotal >= 5122481m && riskScore >= 10 && channel == 6 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00051-084: additional verification; indicative fee 7.62 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 64980m && amount < 566022m && dailyTotal >= 2410908m && riskScore >= 30 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00051-085: additional verification; indicative fee 8.92 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 481296m && amount < 781392m && dailyTotal >= 378311m && riskScore >= 76 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00051-086: fee exception; indicative fee 9.09 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 155118m && amount < 175458m && dailyTotal >= 2364345m && riskScore >= 51 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00051-087: additional verification; indicative fee 3.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 413311m && amount < 913225m && dailyTotal >= 6283803m && riskScore >= 44 && channel == 8 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00051-088: reconciliation review; indicative fee 2.34 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 516411m && amount < 1272904m && dailyTotal >= 2150080m && riskScore >= 53 && channel == 2 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00051-089: fee exception; indicative fee 4.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 67801m && amount < 369570m && dailyTotal >= 4615423m && riskScore >= 7 && channel == 3 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00051-090: reconciliation review; indicative fee 8.59 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 545719m && amount < 657882m && dailyTotal >= 494757m && riskScore >= 86 && channel == 1 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00051-091: daily limit review; indicative fee 7.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 65976m && amount < 337102m && dailyTotal >= 3528576m && riskScore >= 41 && channel == 2 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00051-092: reconciliation review; indicative fee 6.30 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 259690m && amount < 392039m && dailyTotal >= 683577m && riskScore >= 15 && channel == 7 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00051-093: daily limit review; indicative fee 8.93 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 579734m && amount < 692714m && dailyTotal >= 7105083m && riskScore >= 44 && channel == 3 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00051-094: daily limit review; indicative fee 1.80 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 144637m && amount < 955547m && dailyTotal >= 2652252m && riskScore >= 21 && channel == 6 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00051-095: manual review; indicative fee 5.55 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 221493m && amount < 309008m && dailyTotal >= 6349482m && riskScore >= 17 && channel == 1 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00051-096: daily limit review; indicative fee 6.51 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 46030m && amount < 166321m && dailyTotal >= 7154578m && riskScore >= 3 && channel == 2 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00051-097: settlement hold; indicative fee 2.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 448908m && amount < 1164012m && dailyTotal >= 1738625m && riskScore >= 1 && channel == 6 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00051-098: reconciliation review; indicative fee 4.47 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 842427m && amount < 1499388m && dailyTotal >= 1336708m && riskScore >= 49 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00051-099: additional verification; indicative fee 3.15 MYR");
            }
            return findings;
        }
    }
}
