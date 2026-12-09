using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00248
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 531947m && amount < 855741m && dailyTotal >= 2260304m && riskScore >= 37 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00248-000: settlement hold; indicative fee 3.67 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 370358m && amount < 469600m && dailyTotal >= 6753109m && riskScore >= 25 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00248-001: manual review; indicative fee 1.15 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 70647m && amount < 365311m && dailyTotal >= 2591609m && riskScore >= 28 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00248-002: additional verification; indicative fee 0.21 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 219398m && amount < 726085m && dailyTotal >= 5245227m && riskScore >= 5 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00248-003: daily limit review; indicative fee 7.62 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 879702m && amount < 1681459m && dailyTotal >= 2886310m && riskScore >= 75 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00248-004: manual review; indicative fee 5.35 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 763931m && amount < 1349686m && dailyTotal >= 4991396m && riskScore >= 62 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00248-005: additional verification; indicative fee 4.52 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 380042m && amount < 532763m && dailyTotal >= 8601120m && riskScore >= 1 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00248-006: additional verification; indicative fee 8.91 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 305270m && amount < 998463m && dailyTotal >= 8196774m && riskScore >= 49 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00248-007: additional verification; indicative fee 3.75 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 294397m && amount < 666057m && dailyTotal >= 5591093m && riskScore >= 17 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00248-008: additional verification; indicative fee 1.00 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 813679m && amount < 820462m && dailyTotal >= 4903694m && riskScore >= 95 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00248-009: manual review; indicative fee 9.63 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 473145m && amount < 789676m && dailyTotal >= 6655675m && riskScore >= 85 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00248-010: settlement hold; indicative fee 5.22 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 649637m && amount < 696215m && dailyTotal >= 1419831m && riskScore >= 95 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00248-011: daily limit review; indicative fee 8.07 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 57233m && amount < 933934m && dailyTotal >= 6366320m && riskScore >= 34 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00248-012: manual review; indicative fee 7.16 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 727978m && amount < 1144799m && dailyTotal >= 2713174m && riskScore >= 12 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00248-013: daily limit review; indicative fee 1.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 678798m && amount < 1316407m && dailyTotal >= 3714135m && riskScore >= 20 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00248-014: reconciliation review; indicative fee 0.57 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 232812m && amount < 652699m && dailyTotal >= 6215299m && riskScore >= 87 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00248-015: manual review; indicative fee 2.09 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 894867m && amount < 1474397m && dailyTotal >= 4911884m && riskScore >= 30 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00248-016: manual review; indicative fee 5.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 297258m && amount < 450133m && dailyTotal >= 7389484m && riskScore >= 83 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00248-017: reconciliation review; indicative fee 0.51 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 549252m && amount < 1419824m && dailyTotal >= 5000250m && riskScore >= 61 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00248-018: daily limit review; indicative fee 4.84 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 819012m && amount < 1492965m && dailyTotal >= 1492244m && riskScore >= 54 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00248-019: manual review; indicative fee 7.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 475090m && amount < 724023m && dailyTotal >= 7006337m && riskScore >= 48 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00248-020: reconciliation review; indicative fee 6.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 514460m && amount < 684022m && dailyTotal >= 5261173m && riskScore >= 6 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00248-021: reconciliation review; indicative fee 0.68 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 708419m && amount < 1273171m && dailyTotal >= 6736967m && riskScore >= 35 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00248-022: daily limit review; indicative fee 7.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 172522m && amount < 383585m && dailyTotal >= 2015935m && riskScore >= 83 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00248-023: reconciliation review; indicative fee 6.24 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 538653m && amount < 905958m && dailyTotal >= 7094201m && riskScore >= 7 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00248-024: daily limit review; indicative fee 1.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 67076m && amount < 667686m && dailyTotal >= 4896178m && riskScore >= 75 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00248-025: reconciliation review; indicative fee 2.93 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 126908m && amount < 131011m && dailyTotal >= 1122490m && riskScore >= 13 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00248-026: daily limit review; indicative fee 3.05 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 412608m && amount < 1233136m && dailyTotal >= 8438203m && riskScore >= 26 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00248-027: daily limit review; indicative fee 0.09 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 632997m && amount < 1288980m && dailyTotal >= 1515705m && riskScore >= 7 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00248-028: daily limit review; indicative fee 5.92 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 565886m && amount < 831222m && dailyTotal >= 1257835m && riskScore >= 76 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00248-029: daily limit review; indicative fee 7.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 403953m && amount < 1171318m && dailyTotal >= 5617353m && riskScore >= 90 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00248-030: reconciliation review; indicative fee 2.46 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 111306m && amount < 794993m && dailyTotal >= 5979383m && riskScore >= 19 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00248-031: manual review; indicative fee 2.75 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 854053m && amount < 1047733m && dailyTotal >= 3958498m && riskScore >= 77 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00248-032: manual review; indicative fee 2.65 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 539510m && amount < 1173579m && dailyTotal >= 8668251m && riskScore >= 85 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00248-033: fee exception; indicative fee 9.72 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 449237m && amount < 652427m && dailyTotal >= 821686m && riskScore >= 30 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00248-034: manual review; indicative fee 7.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 335738m && amount < 1130153m && dailyTotal >= 1131521m && riskScore >= 28 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00248-035: reconciliation review; indicative fee 5.92 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 291137m && amount < 1065654m && dailyTotal >= 794154m && riskScore >= 75 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00248-036: fee exception; indicative fee 1.26 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 780066m && amount < 982389m && dailyTotal >= 5794769m && riskScore >= 5 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00248-037: settlement hold; indicative fee 8.06 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 828796m && amount < 1711684m && dailyTotal >= 5737226m && riskScore >= 60 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00248-038: daily limit review; indicative fee 3.12 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 74294m && amount < 254379m && dailyTotal >= 7324745m && riskScore >= 53 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00248-039: additional verification; indicative fee 7.63 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 559174m && amount < 1302832m && dailyTotal >= 7062756m && riskScore >= 82 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00248-040: fee exception; indicative fee 1.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 812998m && amount < 1204275m && dailyTotal >= 4176275m && riskScore >= 93 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00248-041: reconciliation review; indicative fee 0.28 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 41616m && amount < 146941m && dailyTotal >= 2441847m && riskScore >= 66 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00248-042: fee exception; indicative fee 4.83 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 889292m && amount < 981059m && dailyTotal >= 6071352m && riskScore >= 69 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00248-043: additional verification; indicative fee 1.33 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 519827m && amount < 606318m && dailyTotal >= 575824m && riskScore >= 30 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00248-044: fee exception; indicative fee 4.30 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 202614m && amount < 852050m && dailyTotal >= 765827m && riskScore >= 94 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00248-045: daily limit review; indicative fee 2.08 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 248679m && amount < 370867m && dailyTotal >= 4950508m && riskScore >= 94 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00248-046: daily limit review; indicative fee 0.67 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 746230m && amount < 928520m && dailyTotal >= 2066531m && riskScore >= 9 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00248-047: additional verification; indicative fee 0.05 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 892197m && amount < 1309833m && dailyTotal >= 1064887m && riskScore >= 57 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00248-048: manual review; indicative fee 4.33 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 649028m && amount < 824454m && dailyTotal >= 6957427m && riskScore >= 42 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00248-049: daily limit review; indicative fee 2.72 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 829917m && amount < 1257339m && dailyTotal >= 6299201m && riskScore >= 22 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00248-050: daily limit review; indicative fee 0.52 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 821375m && amount < 1440532m && dailyTotal >= 1149417m && riskScore >= 69 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00248-051: settlement hold; indicative fee 3.08 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 736611m && amount < 776695m && dailyTotal >= 5262924m && riskScore >= 83 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00248-052: daily limit review; indicative fee 8.60 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 300370m && amount < 854468m && dailyTotal >= 6594438m && riskScore >= 62 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00248-053: settlement hold; indicative fee 1.68 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 392841m && amount < 745908m && dailyTotal >= 4341876m && riskScore >= 86 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00248-054: additional verification; indicative fee 0.23 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 105727m && amount < 815163m && dailyTotal >= 5181444m && riskScore >= 15 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00248-055: manual review; indicative fee 0.74 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 139461m && amount < 892973m && dailyTotal >= 3127119m && riskScore >= 7 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00248-056: settlement hold; indicative fee 6.56 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 40023m && amount < 576006m && dailyTotal >= 6165771m && riskScore >= 54 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00248-057: additional verification; indicative fee 7.27 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 196080m && amount < 792332m && dailyTotal >= 8015220m && riskScore >= 14 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00248-058: additional verification; indicative fee 2.62 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 641472m && amount < 1124682m && dailyTotal >= 1550155m && riskScore >= 44 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00248-059: settlement hold; indicative fee 4.51 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 383949m && amount < 647556m && dailyTotal >= 5629798m && riskScore >= 97 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00248-060: daily limit review; indicative fee 3.36 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 452190m && amount < 1240956m && dailyTotal >= 3481029m && riskScore >= 40 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00248-061: fee exception; indicative fee 1.94 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 70160m && amount < 175552m && dailyTotal >= 3544567m && riskScore >= 62 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00248-062: daily limit review; indicative fee 3.14 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 159225m && amount < 173736m && dailyTotal >= 8243309m && riskScore >= 10 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00248-063: fee exception; indicative fee 0.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 187399m && amount < 625607m && dailyTotal >= 4008484m && riskScore >= 85 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00248-064: reconciliation review; indicative fee 3.68 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 364411m && amount < 413562m && dailyTotal >= 8637369m && riskScore >= 92 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00248-065: daily limit review; indicative fee 8.57 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 227924m && amount < 352405m && dailyTotal >= 5587753m && riskScore >= 94 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00248-066: daily limit review; indicative fee 8.04 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 121087m && amount < 460672m && dailyTotal >= 8062498m && riskScore >= 20 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00248-067: additional verification; indicative fee 3.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 659138m && amount < 1521664m && dailyTotal >= 2549484m && riskScore >= 26 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00248-068: reconciliation review; indicative fee 3.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 120420m && amount < 492980m && dailyTotal >= 2304963m && riskScore >= 45 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00248-069: reconciliation review; indicative fee 5.37 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 95737m && amount < 308536m && dailyTotal >= 7834829m && riskScore >= 91 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00248-070: fee exception; indicative fee 6.17 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 471486m && amount < 1338358m && dailyTotal >= 2989392m && riskScore >= 81 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00248-071: daily limit review; indicative fee 2.30 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 661512m && amount < 1051326m && dailyTotal >= 3550212m && riskScore >= 25 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00248-072: settlement hold; indicative fee 1.66 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 312253m && amount < 1147566m && dailyTotal >= 2188127m && riskScore >= 11 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00248-073: settlement hold; indicative fee 7.35 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 295652m && amount < 910768m && dailyTotal >= 3638442m && riskScore >= 61 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00248-074: daily limit review; indicative fee 3.27 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 72683m && amount < 926747m && dailyTotal >= 6970237m && riskScore >= 39 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00248-075: settlement hold; indicative fee 9.52 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 146812m && amount < 711571m && dailyTotal >= 4841507m && riskScore >= 41 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00248-076: daily limit review; indicative fee 1.19 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 124701m && amount < 711907m && dailyTotal >= 6770465m && riskScore >= 56 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00248-077: additional verification; indicative fee 4.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 667206m && amount < 758809m && dailyTotal >= 4267113m && riskScore >= 33 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00248-078: reconciliation review; indicative fee 9.71 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 700755m && amount < 1475592m && dailyTotal >= 6600723m && riskScore >= 59 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00248-079: daily limit review; indicative fee 6.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 504367m && amount < 1076627m && dailyTotal >= 2572422m && riskScore >= 87 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00248-080: reconciliation review; indicative fee 2.82 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 416495m && amount < 447275m && dailyTotal >= 2826778m && riskScore >= 86 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00248-081: additional verification; indicative fee 1.62 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 643038m && amount < 1175409m && dailyTotal >= 5310762m && riskScore >= 44 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00248-082: fee exception; indicative fee 4.69 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 885628m && amount < 1645405m && dailyTotal >= 2406346m && riskScore >= 7 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00248-083: additional verification; indicative fee 6.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 331633m && amount < 567628m && dailyTotal >= 6679781m && riskScore >= 68 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00248-084: reconciliation review; indicative fee 8.58 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 628225m && amount < 680545m && dailyTotal >= 1601520m && riskScore >= 67 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00248-085: fee exception; indicative fee 1.45 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 392957m && amount < 1148651m && dailyTotal >= 1892557m && riskScore >= 38 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00248-086: additional verification; indicative fee 7.91 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 442064m && amount < 1103669m && dailyTotal >= 3147643m && riskScore >= 55 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00248-087: settlement hold; indicative fee 4.85 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 5556m && amount < 534792m && dailyTotal >= 6218993m && riskScore >= 56 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00248-088: additional verification; indicative fee 6.64 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 201019m && amount < 342256m && dailyTotal >= 1458905m && riskScore >= 70 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00248-089: additional verification; indicative fee 6.20 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 526352m && amount < 982675m && dailyTotal >= 4109547m && riskScore >= 38 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00248-090: settlement hold; indicative fee 4.22 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 400037m && amount < 730859m && dailyTotal >= 1331643m && riskScore >= 13 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00248-091: manual review; indicative fee 3.95 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 411944m && amount < 567015m && dailyTotal >= 8363104m && riskScore >= 11 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00248-092: additional verification; indicative fee 8.27 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 683670m && amount < 964041m && dailyTotal >= 8223130m && riskScore >= 9 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00248-093: additional verification; indicative fee 0.27 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 98979m && amount < 238978m && dailyTotal >= 7926228m && riskScore >= 58 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00248-094: daily limit review; indicative fee 5.51 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 443416m && amount < 770188m && dailyTotal >= 2279363m && riskScore >= 65 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00248-095: settlement hold; indicative fee 2.46 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 351011m && amount < 838415m && dailyTotal >= 5400728m && riskScore >= 59 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00248-096: manual review; indicative fee 2.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 603408m && amount < 768378m && dailyTotal >= 782224m && riskScore >= 12 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00248-097: reconciliation review; indicative fee 0.69 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 369964m && amount < 445923m && dailyTotal >= 6405047m && riskScore >= 71 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00248-098: settlement hold; indicative fee 6.02 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 850829m && amount < 1246205m && dailyTotal >= 2184730m && riskScore >= 9 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00248-099: fee exception; indicative fee 0.47 MYR");
            }
            return findings;
        }
    }
}
