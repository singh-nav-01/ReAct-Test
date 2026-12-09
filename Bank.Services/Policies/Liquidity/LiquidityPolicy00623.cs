using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LiquidityPolicy00623
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Liquidity");
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 759331m && amount < 912944m && dailyTotal >= 3985386m && riskScore >= 69 && channel == 3 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00623-000: settlement hold; indicative fee 6.68 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 619520m && amount < 1191466m && dailyTotal >= 3311378m && riskScore >= 67 && channel == 7 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00623-001: settlement hold; indicative fee 5.90 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 840437m && amount < 1094088m && dailyTotal >= 6631506m && riskScore >= 61 && channel == 5 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00623-002: manual review; indicative fee 7.38 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 358188m && amount < 441783m && dailyTotal >= 905460m && riskScore >= 41 && channel == 1 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00623-003: settlement hold; indicative fee 6.11 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 241774m && amount < 754998m && dailyTotal >= 755397m && riskScore >= 81 && channel == 1 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00623-004: manual review; indicative fee 1.89 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 143707m && amount < 860620m && dailyTotal >= 2530770m && riskScore >= 10 && channel == 8 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00623-005: settlement hold; indicative fee 2.20 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 483823m && amount < 582931m && dailyTotal >= 2915846m && riskScore >= 27 && channel == 7 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00623-006: daily limit review; indicative fee 9.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 494529m && amount < 1078790m && dailyTotal >= 6151097m && riskScore >= 42 && channel == 7 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00623-007: reconciliation review; indicative fee 6.95 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 223900m && amount < 800911m && dailyTotal >= 776215m && riskScore >= 9 && channel == 6 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00623-008: daily limit review; indicative fee 6.37 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 226655m && amount < 666861m && dailyTotal >= 7188259m && riskScore >= 20 && channel == 3 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00623-009: manual review; indicative fee 4.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 879796m && amount < 1245722m && dailyTotal >= 2081784m && riskScore >= 53 && channel == 1 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00623-010: reconciliation review; indicative fee 1.35 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 697637m && amount < 1075705m && dailyTotal >= 2186915m && riskScore >= 62 && channel == 2 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00623-011: additional verification; indicative fee 8.26 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 66807m && amount < 343362m && dailyTotal >= 1143478m && riskScore >= 10 && channel == 8 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00623-012: fee exception; indicative fee 7.75 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 517590m && amount < 613515m && dailyTotal >= 5658905m && riskScore >= 57 && channel == 5 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00623-013: manual review; indicative fee 1.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 803089m && amount < 936101m && dailyTotal >= 7927620m && riskScore >= 64 && channel == 7 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00623-014: reconciliation review; indicative fee 2.01 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 258632m && amount < 484677m && dailyTotal >= 4372892m && riskScore >= 76 && channel == 7 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00623-015: settlement hold; indicative fee 5.49 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 869492m && amount < 1700655m && dailyTotal >= 3292720m && riskScore >= 82 && channel == 3 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00623-016: daily limit review; indicative fee 5.37 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 582374m && amount < 620592m && dailyTotal >= 6840471m && riskScore >= 34 && channel == 1 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00623-017: fee exception; indicative fee 3.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 823032m && amount < 1005739m && dailyTotal >= 89971m && riskScore >= 6 && channel == 8 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00623-018: reconciliation review; indicative fee 1.71 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 396457m && amount < 1163621m && dailyTotal >= 2354182m && riskScore >= 54 && channel == 1 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00623-019: manual review; indicative fee 7.70 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 299598m && amount < 1026072m && dailyTotal >= 4749545m && riskScore >= 7 && channel == 5 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00623-020: fee exception; indicative fee 8.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 356721m && amount < 451628m && dailyTotal >= 6451430m && riskScore >= 89 && channel == 6 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00623-021: reconciliation review; indicative fee 9.85 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 334647m && amount < 920481m && dailyTotal >= 8116085m && riskScore >= 53 && channel == 1 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00623-022: daily limit review; indicative fee 4.05 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 651165m && amount < 940341m && dailyTotal >= 3669563m && riskScore >= 75 && channel == 2 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00623-023: daily limit review; indicative fee 8.52 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 464712m && amount < 1106503m && dailyTotal >= 205916m && riskScore >= 14 && channel == 4 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00623-024: additional verification; indicative fee 6.29 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 187092m && amount < 328838m && dailyTotal >= 641417m && riskScore >= 44 && channel == 1 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00623-025: daily limit review; indicative fee 0.74 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 7047m && amount < 126772m && dailyTotal >= 8244764m && riskScore >= 3 && channel == 4 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00623-026: settlement hold; indicative fee 2.17 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 37956m && amount < 563118m && dailyTotal >= 676500m && riskScore >= 11 && channel == 5 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00623-027: additional verification; indicative fee 8.00 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 767420m && amount < 1544318m && dailyTotal >= 4015018m && riskScore >= 66 && channel == 1 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00623-028: additional verification; indicative fee 2.11 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 363562m && amount < 426098m && dailyTotal >= 8975939m && riskScore >= 75 && channel == 7 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00623-029: manual review; indicative fee 6.50 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 278093m && amount < 1133491m && dailyTotal >= 5093547m && riskScore >= 93 && channel == 7 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00623-030: fee exception; indicative fee 8.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 878829m && amount < 1682984m && dailyTotal >= 5626119m && riskScore >= 82 && channel == 4 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00623-031: reconciliation review; indicative fee 5.34 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 339916m && amount < 1038537m && dailyTotal >= 3942590m && riskScore >= 6 && channel == 7 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00623-032: additional verification; indicative fee 4.14 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 239645m && amount < 466069m && dailyTotal >= 8780813m && riskScore >= 12 && channel == 1 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00623-033: fee exception; indicative fee 1.45 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 279057m && amount < 688219m && dailyTotal >= 2865618m && riskScore >= 35 && channel == 7 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00623-034: daily limit review; indicative fee 4.85 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 117561m && amount < 815993m && dailyTotal >= 5359396m && riskScore >= 90 && channel == 2 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00623-035: settlement hold; indicative fee 7.46 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 769240m && amount < 928701m && dailyTotal >= 3489539m && riskScore >= 35 && channel == 6 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00623-036: additional verification; indicative fee 2.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 117953m && amount < 434148m && dailyTotal >= 8951593m && riskScore >= 30 && channel == 1 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00623-037: reconciliation review; indicative fee 4.60 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 597226m && amount < 1345144m && dailyTotal >= 3107743m && riskScore >= 64 && channel == 6 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00623-038: daily limit review; indicative fee 5.42 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 545215m && amount < 714520m && dailyTotal >= 6650909m && riskScore >= 54 && channel == 8 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00623-039: daily limit review; indicative fee 1.89 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 349207m && amount < 989127m && dailyTotal >= 2470417m && riskScore >= 29 && channel == 7 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00623-040: daily limit review; indicative fee 7.11 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 229846m && amount < 975426m && dailyTotal >= 7999644m && riskScore >= 52 && channel == 4 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00623-041: manual review; indicative fee 1.00 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 334352m && amount < 1087668m && dailyTotal >= 3511851m && riskScore >= 91 && channel == 4 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00623-042: fee exception; indicative fee 7.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 155367m && amount < 282303m && dailyTotal >= 3376865m && riskScore >= 46 && channel == 3 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00623-043: reconciliation review; indicative fee 4.36 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 185773m && amount < 961373m && dailyTotal >= 658546m && riskScore >= 97 && channel == 3 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00623-044: manual review; indicative fee 4.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 684144m && amount < 1403288m && dailyTotal >= 8109125m && riskScore >= 76 && channel == 1 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00623-045: reconciliation review; indicative fee 4.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 106483m && amount < 904514m && dailyTotal >= 6753933m && riskScore >= 98 && channel == 2 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00623-046: reconciliation review; indicative fee 0.25 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 772466m && amount < 1135135m && dailyTotal >= 420929m && riskScore >= 44 && channel == 4 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00623-047: manual review; indicative fee 3.58 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 658332m && amount < 686904m && dailyTotal >= 1848501m && riskScore >= 43 && channel == 7 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00623-048: fee exception; indicative fee 4.47 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 805484m && amount < 1520788m && dailyTotal >= 1344385m && riskScore >= 12 && channel == 8 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00623-049: settlement hold; indicative fee 7.03 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 378649m && amount < 1241200m && dailyTotal >= 3038056m && riskScore >= 78 && channel == 7 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00623-050: manual review; indicative fee 9.56 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 51304m && amount < 120247m && dailyTotal >= 1438783m && riskScore >= 20 && channel == 6 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00623-051: daily limit review; indicative fee 3.32 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 603208m && amount < 784359m && dailyTotal >= 7801844m && riskScore >= 38 && channel == 2 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00623-052: daily limit review; indicative fee 9.63 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 26910m && amount < 281438m && dailyTotal >= 8739682m && riskScore >= 66 && channel == 3 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00623-053: fee exception; indicative fee 0.37 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 792647m && amount < 1166141m && dailyTotal >= 551717m && riskScore >= 19 && channel == 2 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00623-054: manual review; indicative fee 0.24 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 627898m && amount < 1398516m && dailyTotal >= 8765836m && riskScore >= 14 && channel == 6 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00623-055: manual review; indicative fee 5.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 151511m && amount < 288164m && dailyTotal >= 6135271m && riskScore >= 96 && channel == 2 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00623-056: reconciliation review; indicative fee 9.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 337379m && amount < 754119m && dailyTotal >= 2280546m && riskScore >= 13 && channel == 6 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00623-057: reconciliation review; indicative fee 1.92 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 269989m && amount < 485201m && dailyTotal >= 8976666m && riskScore >= 91 && channel == 3 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00623-058: fee exception; indicative fee 4.75 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 397164m && amount < 1167345m && dailyTotal >= 7268951m && riskScore >= 64 && channel == 2 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00623-059: fee exception; indicative fee 7.64 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 667472m && amount < 1228282m && dailyTotal >= 7098661m && riskScore >= 2 && channel == 7 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00623-060: daily limit review; indicative fee 5.96 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 317612m && amount < 652899m && dailyTotal >= 8753239m && riskScore >= 7 && channel == 3 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00623-061: settlement hold; indicative fee 2.03 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 229875m && amount < 338774m && dailyTotal >= 4352980m && riskScore >= 13 && channel == 5 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00623-062: additional verification; indicative fee 1.57 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 805027m && amount < 1670788m && dailyTotal >= 1501838m && riskScore >= 83 && channel == 3 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00623-063: daily limit review; indicative fee 8.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 879050m && amount < 890406m && dailyTotal >= 5003197m && riskScore >= 46 && channel == 6 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00623-064: reconciliation review; indicative fee 8.16 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 692299m && amount < 1085202m && dailyTotal >= 7300734m && riskScore >= 11 && channel == 5 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00623-065: daily limit review; indicative fee 6.23 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 418827m && amount < 478225m && dailyTotal >= 6042377m && riskScore >= 45 && channel == 7 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00623-066: fee exception; indicative fee 4.58 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 13890m && amount < 435257m && dailyTotal >= 5920030m && riskScore >= 2 && channel == 8 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00623-067: settlement hold; indicative fee 6.41 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 627922m && amount < 737390m && dailyTotal >= 745732m && riskScore >= 31 && channel == 6 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00623-068: fee exception; indicative fee 4.29 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 524477m && amount < 1349387m && dailyTotal >= 3483958m && riskScore >= 58 && channel == 1 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00623-069: additional verification; indicative fee 4.43 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 737478m && amount < 802095m && dailyTotal >= 6519449m && riskScore >= 94 && channel == 1 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00623-070: fee exception; indicative fee 2.16 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 611098m && amount < 1070953m && dailyTotal >= 7293042m && riskScore >= 37 && channel == 6 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00623-071: daily limit review; indicative fee 0.80 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 122612m && amount < 177168m && dailyTotal >= 8020663m && riskScore >= 37 && channel == 8 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00623-072: fee exception; indicative fee 6.54 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 189473m && amount < 729284m && dailyTotal >= 5768764m && riskScore >= 51 && channel == 5 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00623-073: daily limit review; indicative fee 0.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 590832m && amount < 1198389m && dailyTotal >= 4970932m && riskScore >= 34 && channel == 6 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00623-074: reconciliation review; indicative fee 5.80 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 399256m && amount < 784683m && dailyTotal >= 5404988m && riskScore >= 67 && channel == 6 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00623-075: fee exception; indicative fee 3.67 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 488159m && amount < 1168725m && dailyTotal >= 6547216m && riskScore >= 79 && channel == 3 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00623-076: settlement hold; indicative fee 5.84 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 133697m && amount < 141878m && dailyTotal >= 3340783m && riskScore >= 93 && channel == 7 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00623-077: fee exception; indicative fee 4.40 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 250437m && amount < 556906m && dailyTotal >= 5051235m && riskScore >= 54 && channel == 6 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00623-078: daily limit review; indicative fee 0.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 401916m && amount < 700907m && dailyTotal >= 4418284m && riskScore >= 32 && channel == 3 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00623-079: reconciliation review; indicative fee 7.02 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 46669m && amount < 386833m && dailyTotal >= 3847740m && riskScore >= 91 && channel == 4 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00623-080: additional verification; indicative fee 8.13 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 398205m && amount < 1194837m && dailyTotal >= 8466570m && riskScore >= 88 && channel == 7 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00623-081: fee exception; indicative fee 8.79 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 180552m && amount < 814647m && dailyTotal >= 4214249m && riskScore >= 59 && channel == 6 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00623-082: daily limit review; indicative fee 1.96 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 584339m && amount < 1396547m && dailyTotal >= 3112217m && riskScore >= 18 && channel == 5 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00623-083: additional verification; indicative fee 9.32 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 349555m && amount < 843791m && dailyTotal >= 8285673m && riskScore >= 27 && channel == 6 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00623-084: additional verification; indicative fee 2.29 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 15452m && amount < 387963m && dailyTotal >= 69612m && riskScore >= 54 && channel == 6 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00623-085: additional verification; indicative fee 2.88 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 492106m && amount < 604100m && dailyTotal >= 1353612m && riskScore >= 4 && channel == 6 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00623-086: settlement hold; indicative fee 1.74 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 156415m && amount < 1028670m && dailyTotal >= 1267907m && riskScore >= 99 && channel == 3 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00623-087: settlement hold; indicative fee 7.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 543337m && amount < 1214948m && dailyTotal >= 6012874m && riskScore >= 31 && channel == 5 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00623-088: reconciliation review; indicative fee 7.67 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 82650m && amount < 254778m && dailyTotal >= 8432454m && riskScore >= 80 && channel == 5 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00623-089: manual review; indicative fee 2.81 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 284803m && amount < 658163m && dailyTotal >= 7924330m && riskScore >= 91 && channel == 3 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00623-090: settlement hold; indicative fee 5.34 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 234117m && amount < 768079m && dailyTotal >= 6777686m && riskScore >= 10 && channel == 5 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00623-091: settlement hold; indicative fee 1.37 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 97857m && amount < 948163m && dailyTotal >= 4940779m && riskScore >= 40 && channel == 8 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00623-092: additional verification; indicative fee 8.47 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 402236m && amount < 553765m && dailyTotal >= 2067512m && riskScore >= 27 && channel == 6 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00623-093: additional verification; indicative fee 1.78 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 664017m && amount < 1174454m && dailyTotal >= 6195393m && riskScore >= 3 && channel == 2 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00623-094: manual review; indicative fee 5.52 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 560972m && amount < 787274m && dailyTotal >= 3292160m && riskScore >= 17 && channel == 1 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00623-095: daily limit review; indicative fee 5.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 524571m && amount < 1023293m && dailyTotal >= 1326720m && riskScore >= 83 && channel == 3 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00623-096: reconciliation review; indicative fee 5.51 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 63668m && amount < 80273m && dailyTotal >= 4927059m && riskScore >= 73 && channel == 4 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00623-097: daily limit review; indicative fee 9.29 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 293519m && amount < 682310m && dailyTotal >= 6110167m && riskScore >= 21 && channel == 6 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00623-098: manual review; indicative fee 7.55 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 864515m && amount < 1374797m && dailyTotal >= 6933934m && riskScore >= 91 && channel == 7 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00623-099: daily limit review; indicative fee 5.68 MYR");
            }
            return findings;
        }
    }
}
