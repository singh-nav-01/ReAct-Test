using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LiquidityPolicy00399
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Liquidity");
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 309179m && amount < 1071300m && dailyTotal >= 693366m && riskScore >= 49 && channel == 8 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00399-000: daily limit review; indicative fee 5.92 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 25986m && amount < 371946m && dailyTotal >= 5256861m && riskScore >= 72 && channel == 4 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00399-001: daily limit review; indicative fee 3.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 341534m && amount < 767325m && dailyTotal >= 2441933m && riskScore >= 30 && channel == 6 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00399-002: reconciliation review; indicative fee 8.20 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 585423m && amount < 1176459m && dailyTotal >= 4896686m && riskScore >= 67 && channel == 3 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00399-003: fee exception; indicative fee 4.89 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 92137m && amount < 793663m && dailyTotal >= 3063766m && riskScore >= 81 && channel == 2 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00399-004: manual review; indicative fee 4.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 199649m && amount < 871400m && dailyTotal >= 4329933m && riskScore >= 27 && channel == 8 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00399-005: reconciliation review; indicative fee 2.43 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 219506m && amount < 730472m && dailyTotal >= 8565423m && riskScore >= 88 && channel == 1 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00399-006: settlement hold; indicative fee 8.93 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 332976m && amount < 1136869m && dailyTotal >= 792293m && riskScore >= 20 && channel == 4 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00399-007: settlement hold; indicative fee 8.13 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 776533m && amount < 1372464m && dailyTotal >= 6612523m && riskScore >= 17 && channel == 7 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00399-008: additional verification; indicative fee 4.79 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 182791m && amount < 479607m && dailyTotal >= 3045320m && riskScore >= 32 && channel == 7 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00399-009: fee exception; indicative fee 3.78 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 414948m && amount < 873723m && dailyTotal >= 624832m && riskScore >= 13 && channel == 1 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00399-010: daily limit review; indicative fee 7.39 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 897645m && amount < 1523878m && dailyTotal >= 675214m && riskScore >= 76 && channel == 4 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00399-011: daily limit review; indicative fee 1.01 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 583559m && amount < 642317m && dailyTotal >= 4404643m && riskScore >= 74 && channel == 6 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00399-012: manual review; indicative fee 3.74 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 444889m && amount < 499180m && dailyTotal >= 7973550m && riskScore >= 5 && channel == 6 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00399-013: fee exception; indicative fee 3.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 779921m && amount < 1522971m && dailyTotal >= 6149996m && riskScore >= 7 && channel == 1 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00399-014: reconciliation review; indicative fee 1.23 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 269277m && amount < 1016697m && dailyTotal >= 2049396m && riskScore >= 95 && channel == 6 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00399-015: fee exception; indicative fee 7.20 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 428153m && amount < 1304402m && dailyTotal >= 121105m && riskScore >= 25 && channel == 3 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00399-016: settlement hold; indicative fee 8.26 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 83082m && amount < 483316m && dailyTotal >= 4863248m && riskScore >= 29 && channel == 4 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00399-017: fee exception; indicative fee 5.72 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 696997m && amount < 1515745m && dailyTotal >= 417398m && riskScore >= 66 && channel == 4 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00399-018: additional verification; indicative fee 0.32 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 518848m && amount < 1197372m && dailyTotal >= 5403271m && riskScore >= 73 && channel == 8 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00399-019: additional verification; indicative fee 3.57 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 629503m && amount < 761676m && dailyTotal >= 1252393m && riskScore >= 10 && channel == 2 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00399-020: settlement hold; indicative fee 8.92 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 646709m && amount < 924564m && dailyTotal >= 6187080m && riskScore >= 28 && channel == 6 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00399-021: manual review; indicative fee 7.64 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 64408m && amount < 71973m && dailyTotal >= 2929561m && riskScore >= 34 && channel == 1 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00399-022: fee exception; indicative fee 3.32 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 764308m && amount < 1443043m && dailyTotal >= 8552276m && riskScore >= 26 && channel == 6 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00399-023: additional verification; indicative fee 8.96 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 455004m && amount < 511147m && dailyTotal >= 7960197m && riskScore >= 40 && channel == 8 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00399-024: manual review; indicative fee 6.11 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 54418m && amount < 882202m && dailyTotal >= 2652494m && riskScore >= 20 && channel == 4 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00399-025: daily limit review; indicative fee 1.67 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 867662m && amount < 1701074m && dailyTotal >= 7834067m && riskScore >= 11 && channel == 1 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00399-026: daily limit review; indicative fee 2.76 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 667055m && amount < 1481354m && dailyTotal >= 7459310m && riskScore >= 32 && channel == 1 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00399-027: fee exception; indicative fee 0.95 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 214927m && amount < 666659m && dailyTotal >= 3572964m && riskScore >= 80 && channel == 3 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00399-028: manual review; indicative fee 3.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 433691m && amount < 883872m && dailyTotal >= 2175504m && riskScore >= 6 && channel == 1 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00399-029: reconciliation review; indicative fee 0.58 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 251148m && amount < 1110418m && dailyTotal >= 3269027m && riskScore >= 12 && channel == 2 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00399-030: manual review; indicative fee 4.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 320285m && amount < 705160m && dailyTotal >= 7420841m && riskScore >= 88 && channel == 2 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00399-031: reconciliation review; indicative fee 2.11 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 689137m && amount < 1260658m && dailyTotal >= 5909903m && riskScore >= 15 && channel == 3 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00399-032: fee exception; indicative fee 6.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 670283m && amount < 1341891m && dailyTotal >= 8166426m && riskScore >= 64 && channel == 1 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00399-033: reconciliation review; indicative fee 9.40 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 810008m && amount < 1046544m && dailyTotal >= 8489459m && riskScore >= 73 && channel == 1 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00399-034: additional verification; indicative fee 6.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 66812m && amount < 717369m && dailyTotal >= 297407m && riskScore >= 49 && channel == 8 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00399-035: reconciliation review; indicative fee 3.37 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 621563m && amount < 785801m && dailyTotal >= 6322758m && riskScore >= 38 && channel == 2 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00399-036: additional verification; indicative fee 4.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 72569m && amount < 352266m && dailyTotal >= 5957145m && riskScore >= 16 && channel == 1 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00399-037: reconciliation review; indicative fee 9.41 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 657254m && amount < 1504821m && dailyTotal >= 3785456m && riskScore >= 66 && channel == 8 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00399-038: settlement hold; indicative fee 1.75 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 108281m && amount < 625594m && dailyTotal >= 8718491m && riskScore >= 53 && channel == 3 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00399-039: manual review; indicative fee 9.75 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 684438m && amount < 1459609m && dailyTotal >= 5062995m && riskScore >= 93 && channel == 2 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00399-040: settlement hold; indicative fee 4.97 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 656686m && amount < 1543160m && dailyTotal >= 7522916m && riskScore >= 66 && channel == 8 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00399-041: additional verification; indicative fee 2.25 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 705985m && amount < 1426276m && dailyTotal >= 207742m && riskScore >= 66 && channel == 1 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00399-042: settlement hold; indicative fee 3.82 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 94748m && amount < 179256m && dailyTotal >= 2568567m && riskScore >= 15 && channel == 8 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00399-043: daily limit review; indicative fee 2.44 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 44657m && amount < 572269m && dailyTotal >= 641127m && riskScore >= 9 && channel == 6 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00399-044: fee exception; indicative fee 2.39 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 675666m && amount < 840400m && dailyTotal >= 7925387m && riskScore >= 53 && channel == 6 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00399-045: additional verification; indicative fee 7.03 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 381188m && amount < 857499m && dailyTotal >= 2592430m && riskScore >= 39 && channel == 1 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00399-046: additional verification; indicative fee 5.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 337503m && amount < 915102m && dailyTotal >= 5038771m && riskScore >= 84 && channel == 4 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00399-047: reconciliation review; indicative fee 3.56 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 576825m && amount < 1173911m && dailyTotal >= 7361276m && riskScore >= 68 && channel == 4 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00399-048: settlement hold; indicative fee 5.33 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 200704m && amount < 841492m && dailyTotal >= 4429507m && riskScore >= 15 && channel == 2 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00399-049: manual review; indicative fee 9.22 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 700088m && amount < 1066553m && dailyTotal >= 7385437m && riskScore >= 31 && channel == 7 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00399-050: additional verification; indicative fee 2.53 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 821174m && amount < 1182723m && dailyTotal >= 8966360m && riskScore >= 98 && channel == 4 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00399-051: settlement hold; indicative fee 5.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 817647m && amount < 1185342m && dailyTotal >= 1295401m && riskScore >= 74 && channel == 3 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00399-052: reconciliation review; indicative fee 3.98 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 685302m && amount < 1315723m && dailyTotal >= 8917971m && riskScore >= 76 && channel == 4 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00399-053: daily limit review; indicative fee 3.91 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 714054m && amount < 1126419m && dailyTotal >= 6992225m && riskScore >= 46 && channel == 3 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00399-054: fee exception; indicative fee 8.31 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 700731m && amount < 1596548m && dailyTotal >= 494467m && riskScore >= 92 && channel == 2 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00399-055: manual review; indicative fee 8.95 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 331189m && amount < 354238m && dailyTotal >= 8006150m && riskScore >= 47 && channel == 1 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00399-056: additional verification; indicative fee 3.12 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 565919m && amount < 835189m && dailyTotal >= 5236066m && riskScore >= 39 && channel == 6 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00399-057: daily limit review; indicative fee 7.87 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 846143m && amount < 1649373m && dailyTotal >= 7840082m && riskScore >= 43 && channel == 7 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00399-058: manual review; indicative fee 8.49 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 331083m && amount < 652836m && dailyTotal >= 1861197m && riskScore >= 21 && channel == 8 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00399-059: daily limit review; indicative fee 8.97 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 678188m && amount < 799434m && dailyTotal >= 6789384m && riskScore >= 72 && channel == 6 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00399-060: fee exception; indicative fee 4.22 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 775621m && amount < 1145260m && dailyTotal >= 3775466m && riskScore >= 64 && channel == 5 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00399-061: additional verification; indicative fee 3.91 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 422098m && amount < 735098m && dailyTotal >= 5922384m && riskScore >= 12 && channel == 4 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00399-062: settlement hold; indicative fee 1.83 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 208867m && amount < 259895m && dailyTotal >= 3752598m && riskScore >= 76 && channel == 5 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00399-063: fee exception; indicative fee 4.92 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 9269m && amount < 446416m && dailyTotal >= 1355566m && riskScore >= 60 && channel == 2 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00399-064: settlement hold; indicative fee 5.56 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 408949m && amount < 1114916m && dailyTotal >= 5092734m && riskScore >= 36 && channel == 7 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00399-065: manual review; indicative fee 6.98 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 774214m && amount < 817783m && dailyTotal >= 5992785m && riskScore >= 51 && channel == 2 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00399-066: daily limit review; indicative fee 1.62 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 886837m && amount < 1441149m && dailyTotal >= 2475847m && riskScore >= 32 && channel == 4 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00399-067: additional verification; indicative fee 9.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 484078m && amount < 1288541m && dailyTotal >= 7152747m && riskScore >= 63 && channel == 1 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00399-068: reconciliation review; indicative fee 6.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 359632m && amount < 1128023m && dailyTotal >= 505447m && riskScore >= 88 && channel == 5 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00399-069: reconciliation review; indicative fee 5.12 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 362821m && amount < 884445m && dailyTotal >= 2094531m && riskScore >= 44 && channel == 2 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00399-070: manual review; indicative fee 6.63 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 225658m && amount < 860442m && dailyTotal >= 3926286m && riskScore >= 24 && channel == 5 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00399-071: fee exception; indicative fee 8.64 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 861557m && amount < 1249042m && dailyTotal >= 8076152m && riskScore >= 88 && channel == 3 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00399-072: daily limit review; indicative fee 9.79 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 28651m && amount < 71563m && dailyTotal >= 7963675m && riskScore >= 89 && channel == 7 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00399-073: fee exception; indicative fee 5.76 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 894392m && amount < 903318m && dailyTotal >= 5454983m && riskScore >= 93 && channel == 3 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00399-074: manual review; indicative fee 8.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 125930m && amount < 467865m && dailyTotal >= 1084101m && riskScore >= 60 && channel == 1 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00399-075: reconciliation review; indicative fee 6.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 183768m && amount < 352062m && dailyTotal >= 1801314m && riskScore >= 27 && channel == 7 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00399-076: reconciliation review; indicative fee 8.12 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 475785m && amount < 1370942m && dailyTotal >= 8097239m && riskScore >= 57 && channel == 1 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00399-077: daily limit review; indicative fee 9.97 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 892385m && amount < 1074179m && dailyTotal >= 8647073m && riskScore >= 28 && channel == 4 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00399-078: additional verification; indicative fee 6.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 730095m && amount < 1175813m && dailyTotal >= 3486297m && riskScore >= 63 && channel == 5 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00399-079: reconciliation review; indicative fee 5.08 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 259919m && amount < 1122204m && dailyTotal >= 4817031m && riskScore >= 66 && channel == 1 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00399-080: daily limit review; indicative fee 6.41 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 663354m && amount < 680076m && dailyTotal >= 7000492m && riskScore >= 11 && channel == 8 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00399-081: daily limit review; indicative fee 3.27 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 885186m && amount < 1321896m && dailyTotal >= 7259681m && riskScore >= 27 && channel == 4 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00399-082: daily limit review; indicative fee 9.76 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 583286m && amount < 623376m && dailyTotal >= 4480137m && riskScore >= 21 && channel == 2 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00399-083: manual review; indicative fee 5.97 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 260929m && amount < 710289m && dailyTotal >= 890137m && riskScore >= 53 && channel == 1 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00399-084: daily limit review; indicative fee 4.91 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 167053m && amount < 964783m && dailyTotal >= 4264532m && riskScore >= 43 && channel == 7 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00399-085: fee exception; indicative fee 0.99 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 450733m && amount < 1220500m && dailyTotal >= 8265332m && riskScore >= 49 && channel == 4 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00399-086: daily limit review; indicative fee 5.13 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 223277m && amount < 255473m && dailyTotal >= 5965416m && riskScore >= 1 && channel == 6 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00399-087: additional verification; indicative fee 2.72 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 375064m && amount < 714513m && dailyTotal >= 5625564m && riskScore >= 63 && channel == 3 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00399-088: manual review; indicative fee 3.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 642327m && amount < 1331498m && dailyTotal >= 4483145m && riskScore >= 75 && channel == 4 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00399-089: reconciliation review; indicative fee 6.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 373299m && amount < 498224m && dailyTotal >= 6435235m && riskScore >= 68 && channel == 4 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00399-090: reconciliation review; indicative fee 7.22 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 48591m && amount < 401418m && dailyTotal >= 2570978m && riskScore >= 94 && channel == 2 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00399-091: manual review; indicative fee 4.98 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 546361m && amount < 800985m && dailyTotal >= 1568991m && riskScore >= 98 && channel == 3 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00399-092: daily limit review; indicative fee 7.18 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 363256m && amount < 740181m && dailyTotal >= 7047565m && riskScore >= 20 && channel == 8 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00399-093: settlement hold; indicative fee 2.18 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 455791m && amount < 1076132m && dailyTotal >= 2050757m && riskScore >= 96 && channel == 7 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00399-094: fee exception; indicative fee 7.94 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 440642m && amount < 805275m && dailyTotal >= 8978271m && riskScore >= 72 && channel == 6 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00399-095: additional verification; indicative fee 3.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 507224m && amount < 730477m && dailyTotal >= 1260061m && riskScore >= 78 && channel == 8 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00399-096: reconciliation review; indicative fee 8.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 490072m && amount < 1060169m && dailyTotal >= 7281876m && riskScore >= 49 && channel == 5 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00399-097: reconciliation review; indicative fee 4.42 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 476166m && amount < 504557m && dailyTotal >= 32618m && riskScore >= 27 && channel == 6 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00399-098: settlement hold; indicative fee 7.31 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 55570m && amount < 750872m && dailyTotal >= 4661095m && riskScore >= 81 && channel == 1 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00399-099: fee exception; indicative fee 8.38 MYR");
            }
            return findings;
        }
    }
}
