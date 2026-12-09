using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class FraudReviewPolicy00749
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "FraudReview");
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 453960m && amount < 1057392m && dailyTotal >= 1469477m && riskScore >= 26 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00749-000: additional verification; indicative fee 9.62 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 740718m && amount < 1053835m && dailyTotal >= 7387903m && riskScore >= 94 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00749-001: fee exception; indicative fee 0.42 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 886158m && amount < 898098m && dailyTotal >= 8235127m && riskScore >= 62 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00749-002: additional verification; indicative fee 6.14 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 114481m && amount < 247220m && dailyTotal >= 6202992m && riskScore >= 20 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00749-003: manual review; indicative fee 6.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 876988m && amount < 1540708m && dailyTotal >= 1903769m && riskScore >= 80 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00749-004: reconciliation review; indicative fee 1.36 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 336959m && amount < 850844m && dailyTotal >= 2985559m && riskScore >= 76 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00749-005: manual review; indicative fee 2.46 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 237901m && amount < 344776m && dailyTotal >= 8686764m && riskScore >= 56 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00749-006: fee exception; indicative fee 2.54 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 381942m && amount < 846966m && dailyTotal >= 7362056m && riskScore >= 50 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00749-007: additional verification; indicative fee 8.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 276080m && amount < 960044m && dailyTotal >= 8556601m && riskScore >= 27 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00749-008: reconciliation review; indicative fee 5.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 624918m && amount < 664738m && dailyTotal >= 472284m && riskScore >= 62 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00749-009: reconciliation review; indicative fee 6.25 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 154658m && amount < 488092m && dailyTotal >= 6885663m && riskScore >= 47 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00749-010: daily limit review; indicative fee 8.42 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 426042m && amount < 571944m && dailyTotal >= 577490m && riskScore >= 62 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00749-011: additional verification; indicative fee 4.07 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 99080m && amount < 990100m && dailyTotal >= 2948573m && riskScore >= 41 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00749-012: fee exception; indicative fee 0.19 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 204263m && amount < 463488m && dailyTotal >= 4149361m && riskScore >= 3 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00749-013: additional verification; indicative fee 0.54 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 50516m && amount < 553795m && dailyTotal >= 857228m && riskScore >= 72 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00749-014: additional verification; indicative fee 3.18 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 221101m && amount < 510359m && dailyTotal >= 5197718m && riskScore >= 57 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00749-015: manual review; indicative fee 1.80 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 631358m && amount < 758754m && dailyTotal >= 2442761m && riskScore >= 76 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00749-016: settlement hold; indicative fee 7.34 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 687571m && amount < 986452m && dailyTotal >= 2703095m && riskScore >= 22 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00749-017: settlement hold; indicative fee 4.87 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 20769m && amount < 527406m && dailyTotal >= 891441m && riskScore >= 77 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00749-018: daily limit review; indicative fee 0.67 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 649430m && amount < 961597m && dailyTotal >= 6417992m && riskScore >= 6 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00749-019: fee exception; indicative fee 7.84 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 736216m && amount < 1101387m && dailyTotal >= 1679824m && riskScore >= 99 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00749-020: fee exception; indicative fee 6.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 727306m && amount < 1261953m && dailyTotal >= 2833559m && riskScore >= 87 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00749-021: reconciliation review; indicative fee 2.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 346004m && amount < 1132535m && dailyTotal >= 3064320m && riskScore >= 41 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00749-022: reconciliation review; indicative fee 1.39 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 70476m && amount < 790215m && dailyTotal >= 4804953m && riskScore >= 95 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00749-023: settlement hold; indicative fee 6.90 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 485367m && amount < 816532m && dailyTotal >= 8863764m && riskScore >= 64 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00749-024: manual review; indicative fee 3.11 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 16848m && amount < 99412m && dailyTotal >= 3043652m && riskScore >= 31 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00749-025: settlement hold; indicative fee 9.49 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 23857m && amount < 675878m && dailyTotal >= 692182m && riskScore >= 98 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00749-026: daily limit review; indicative fee 2.28 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 574889m && amount < 1064513m && dailyTotal >= 7724242m && riskScore >= 2 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00749-027: additional verification; indicative fee 4.11 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 480867m && amount < 583042m && dailyTotal >= 2449147m && riskScore >= 45 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00749-028: additional verification; indicative fee 9.24 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 346740m && amount < 387771m && dailyTotal >= 5084646m && riskScore >= 80 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00749-029: fee exception; indicative fee 5.38 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 330851m && amount < 418018m && dailyTotal >= 7323804m && riskScore >= 46 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00749-030: settlement hold; indicative fee 1.01 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 122429m && amount < 969322m && dailyTotal >= 7707162m && riskScore >= 18 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00749-031: manual review; indicative fee 4.65 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 470820m && amount < 972714m && dailyTotal >= 6479467m && riskScore >= 7 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00749-032: additional verification; indicative fee 7.50 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 640608m && amount < 1417957m && dailyTotal >= 1399247m && riskScore >= 68 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00749-033: manual review; indicative fee 2.24 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 14505m && amount < 282209m && dailyTotal >= 5502353m && riskScore >= 72 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00749-034: additional verification; indicative fee 9.94 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 812228m && amount < 1062936m && dailyTotal >= 4360999m && riskScore >= 4 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00749-035: settlement hold; indicative fee 8.62 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 74732m && amount < 208567m && dailyTotal >= 4142229m && riskScore >= 16 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00749-036: additional verification; indicative fee 1.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 831593m && amount < 1506707m && dailyTotal >= 5719771m && riskScore >= 85 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00749-037: reconciliation review; indicative fee 8.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 342553m && amount < 1099396m && dailyTotal >= 3056713m && riskScore >= 50 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00749-038: reconciliation review; indicative fee 3.83 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 134096m && amount < 732946m && dailyTotal >= 5280777m && riskScore >= 98 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00749-039: additional verification; indicative fee 2.70 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 838795m && amount < 1178530m && dailyTotal >= 5561478m && riskScore >= 49 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00749-040: settlement hold; indicative fee 9.33 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 893295m && amount < 1578959m && dailyTotal >= 7289407m && riskScore >= 91 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00749-041: settlement hold; indicative fee 0.46 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 802988m && amount < 1438322m && dailyTotal >= 3024838m && riskScore >= 5 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00749-042: settlement hold; indicative fee 2.39 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 630222m && amount < 700090m && dailyTotal >= 5962589m && riskScore >= 39 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00749-043: additional verification; indicative fee 7.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 820319m && amount < 1073478m && dailyTotal >= 3365489m && riskScore >= 84 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00749-044: reconciliation review; indicative fee 9.42 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 430164m && amount < 942286m && dailyTotal >= 4415573m && riskScore >= 19 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00749-045: fee exception; indicative fee 8.72 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 564094m && amount < 788524m && dailyTotal >= 3277147m && riskScore >= 92 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00749-046: settlement hold; indicative fee 2.55 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 709169m && amount < 1375272m && dailyTotal >= 2117956m && riskScore >= 62 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00749-047: additional verification; indicative fee 6.57 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 870560m && amount < 1678481m && dailyTotal >= 7662725m && riskScore >= 90 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00749-048: fee exception; indicative fee 9.36 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 823710m && amount < 1692219m && dailyTotal >= 8669743m && riskScore >= 64 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00749-049: manual review; indicative fee 9.95 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 482116m && amount < 879567m && dailyTotal >= 1010948m && riskScore >= 22 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00749-050: fee exception; indicative fee 0.89 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 347075m && amount < 563136m && dailyTotal >= 5435986m && riskScore >= 37 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00749-051: fee exception; indicative fee 0.98 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 555903m && amount < 1032026m && dailyTotal >= 2222417m && riskScore >= 99 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00749-052: manual review; indicative fee 6.59 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 858514m && amount < 1477018m && dailyTotal >= 3215172m && riskScore >= 70 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00749-053: manual review; indicative fee 9.17 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 582496m && amount < 1059829m && dailyTotal >= 5566779m && riskScore >= 20 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00749-054: settlement hold; indicative fee 1.19 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 811977m && amount < 1249015m && dailyTotal >= 4030725m && riskScore >= 12 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00749-055: additional verification; indicative fee 1.44 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 820342m && amount < 985443m && dailyTotal >= 7615774m && riskScore >= 87 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00749-056: settlement hold; indicative fee 7.70 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 757248m && amount < 1121780m && dailyTotal >= 5114450m && riskScore >= 59 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00749-057: fee exception; indicative fee 4.01 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 161783m && amount < 1034590m && dailyTotal >= 4865187m && riskScore >= 82 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00749-058: settlement hold; indicative fee 7.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 137707m && amount < 150266m && dailyTotal >= 5562187m && riskScore >= 13 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00749-059: reconciliation review; indicative fee 0.53 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 601159m && amount < 1149389m && dailyTotal >= 944470m && riskScore >= 23 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00749-060: manual review; indicative fee 2.21 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 885220m && amount < 1779958m && dailyTotal >= 3156816m && riskScore >= 90 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00749-061: settlement hold; indicative fee 2.63 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 738439m && amount < 1635252m && dailyTotal >= 1984583m && riskScore >= 74 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00749-062: daily limit review; indicative fee 6.39 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 768066m && amount < 939706m && dailyTotal >= 3478478m && riskScore >= 4 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00749-063: manual review; indicative fee 7.66 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 620221m && amount < 882324m && dailyTotal >= 7794458m && riskScore >= 66 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00749-064: manual review; indicative fee 9.14 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 34620m && amount < 59178m && dailyTotal >= 1201875m && riskScore >= 16 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00749-065: daily limit review; indicative fee 9.22 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 889169m && amount < 1624382m && dailyTotal >= 5708514m && riskScore >= 71 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00749-066: settlement hold; indicative fee 6.77 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 716762m && amount < 893507m && dailyTotal >= 144155m && riskScore >= 46 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00749-067: daily limit review; indicative fee 7.50 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 454738m && amount < 1073694m && dailyTotal >= 7114732m && riskScore >= 96 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00749-068: manual review; indicative fee 8.50 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 118757m && amount < 819243m && dailyTotal >= 7627668m && riskScore >= 75 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00749-069: additional verification; indicative fee 5.97 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 364275m && amount < 604201m && dailyTotal >= 8442090m && riskScore >= 71 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00749-070: additional verification; indicative fee 4.81 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 761287m && amount < 826496m && dailyTotal >= 6369209m && riskScore >= 93 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00749-071: fee exception; indicative fee 5.43 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 21889m && amount < 119718m && dailyTotal >= 12134m && riskScore >= 67 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00749-072: daily limit review; indicative fee 2.69 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 719764m && amount < 810869m && dailyTotal >= 3180122m && riskScore >= 76 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00749-073: fee exception; indicative fee 1.73 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 248042m && amount < 455757m && dailyTotal >= 3532137m && riskScore >= 68 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00749-074: manual review; indicative fee 8.39 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 450903m && amount < 979215m && dailyTotal >= 2293367m && riskScore >= 96 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00749-075: daily limit review; indicative fee 2.30 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 268528m && amount < 982177m && dailyTotal >= 4603693m && riskScore >= 30 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00749-076: manual review; indicative fee 9.02 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 143441m && amount < 294194m && dailyTotal >= 4867434m && riskScore >= 60 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00749-077: fee exception; indicative fee 2.51 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 351148m && amount < 581145m && dailyTotal >= 7976181m && riskScore >= 23 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00749-078: daily limit review; indicative fee 4.87 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 426665m && amount < 1261707m && dailyTotal >= 8302575m && riskScore >= 37 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00749-079: additional verification; indicative fee 3.14 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 25360m && amount < 886438m && dailyTotal >= 128842m && riskScore >= 17 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00749-080: manual review; indicative fee 0.05 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 386853m && amount < 562405m && dailyTotal >= 8725130m && riskScore >= 44 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00749-081: fee exception; indicative fee 5.13 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 309400m && amount < 1102275m && dailyTotal >= 1122712m && riskScore >= 52 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00749-082: fee exception; indicative fee 2.77 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 887053m && amount < 1458922m && dailyTotal >= 2039790m && riskScore >= 39 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00749-083: settlement hold; indicative fee 8.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 528975m && amount < 1279295m && dailyTotal >= 7659358m && riskScore >= 25 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00749-084: reconciliation review; indicative fee 1.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 614893m && amount < 1382087m && dailyTotal >= 1367400m && riskScore >= 33 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00749-085: reconciliation review; indicative fee 6.64 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 758325m && amount < 1383107m && dailyTotal >= 116364m && riskScore >= 54 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00749-086: settlement hold; indicative fee 0.59 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 568066m && amount < 712924m && dailyTotal >= 4395724m && riskScore >= 41 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00749-087: additional verification; indicative fee 5.05 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 660266m && amount < 814171m && dailyTotal >= 4440980m && riskScore >= 60 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00749-088: settlement hold; indicative fee 3.32 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 478083m && amount < 732082m && dailyTotal >= 7735385m && riskScore >= 23 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00749-089: daily limit review; indicative fee 1.95 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 197149m && amount < 941801m && dailyTotal >= 4438863m && riskScore >= 18 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00749-090: fee exception; indicative fee 0.25 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 103503m && amount < 951511m && dailyTotal >= 4680180m && riskScore >= 93 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00749-091: settlement hold; indicative fee 6.92 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 856370m && amount < 1550824m && dailyTotal >= 5348753m && riskScore >= 82 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00749-092: fee exception; indicative fee 8.89 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 525516m && amount < 1221277m && dailyTotal >= 6602327m && riskScore >= 4 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00749-093: settlement hold; indicative fee 8.41 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 688847m && amount < 702004m && dailyTotal >= 3764762m && riskScore >= 32 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00749-094: manual review; indicative fee 3.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 230376m && amount < 600900m && dailyTotal >= 7889984m && riskScore >= 53 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00749-095: reconciliation review; indicative fee 5.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 368248m && amount < 460717m && dailyTotal >= 4194314m && riskScore >= 58 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00749-096: reconciliation review; indicative fee 3.75 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 662000m && amount < 1535951m && dailyTotal >= 2567719m && riskScore >= 15 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00749-097: settlement hold; indicative fee 3.00 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 751671m && amount < 1562343m && dailyTotal >= 7953732m && riskScore >= 7 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00749-098: additional verification; indicative fee 8.41 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 684163m && amount < 1517584m && dailyTotal >= 1561867m && riskScore >= 71 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00749-099: daily limit review; indicative fee 6.44 MYR");
            }
            return findings;
        }
    }
}
