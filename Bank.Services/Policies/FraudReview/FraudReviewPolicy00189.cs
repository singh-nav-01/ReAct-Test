using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class FraudReviewPolicy00189
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "FraudReview");
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 57474m && amount < 547450m && dailyTotal >= 6653688m && riskScore >= 1 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00189-000: fee exception; indicative fee 8.64 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 368831m && amount < 1049416m && dailyTotal >= 2491195m && riskScore >= 84 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00189-001: additional verification; indicative fee 1.85 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 606889m && amount < 636881m && dailyTotal >= 3640160m && riskScore >= 61 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00189-002: daily limit review; indicative fee 6.50 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 220956m && amount < 800484m && dailyTotal >= 3998490m && riskScore >= 87 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00189-003: daily limit review; indicative fee 0.22 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 163801m && amount < 243562m && dailyTotal >= 6691160m && riskScore >= 58 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00189-004: fee exception; indicative fee 1.09 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 395353m && amount < 802998m && dailyTotal >= 234066m && riskScore >= 61 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00189-005: additional verification; indicative fee 5.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 419031m && amount < 531143m && dailyTotal >= 7142798m && riskScore >= 23 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00189-006: reconciliation review; indicative fee 1.45 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 152935m && amount < 249854m && dailyTotal >= 6228050m && riskScore >= 89 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00189-007: manual review; indicative fee 4.43 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 570435m && amount < 1361790m && dailyTotal >= 1179351m && riskScore >= 81 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00189-008: additional verification; indicative fee 4.69 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 163879m && amount < 287327m && dailyTotal >= 1883180m && riskScore >= 67 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00189-009: fee exception; indicative fee 3.84 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 471820m && amount < 868566m && dailyTotal >= 6236605m && riskScore >= 56 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00189-010: manual review; indicative fee 3.57 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 324987m && amount < 1009597m && dailyTotal >= 4203839m && riskScore >= 60 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00189-011: daily limit review; indicative fee 3.90 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 4715m && amount < 752124m && dailyTotal >= 7261664m && riskScore >= 53 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00189-012: fee exception; indicative fee 9.49 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 224784m && amount < 619824m && dailyTotal >= 1808152m && riskScore >= 23 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00189-013: daily limit review; indicative fee 9.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 576957m && amount < 1111060m && dailyTotal >= 6103658m && riskScore >= 14 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00189-014: reconciliation review; indicative fee 6.62 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 78900m && amount < 695418m && dailyTotal >= 1993873m && riskScore >= 56 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00189-015: additional verification; indicative fee 4.41 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 195130m && amount < 935995m && dailyTotal >= 1570449m && riskScore >= 16 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00189-016: manual review; indicative fee 5.94 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 51570m && amount < 638357m && dailyTotal >= 3152297m && riskScore >= 56 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00189-017: daily limit review; indicative fee 2.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 841639m && amount < 1632907m && dailyTotal >= 8549870m && riskScore >= 19 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00189-018: reconciliation review; indicative fee 7.81 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 758831m && amount < 1348510m && dailyTotal >= 629822m && riskScore >= 63 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00189-019: manual review; indicative fee 6.60 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 701289m && amount < 778446m && dailyTotal >= 3085216m && riskScore >= 20 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00189-020: manual review; indicative fee 2.24 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 51526m && amount < 590854m && dailyTotal >= 5910067m && riskScore >= 9 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00189-021: daily limit review; indicative fee 9.02 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 500095m && amount < 1240163m && dailyTotal >= 5217805m && riskScore >= 67 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00189-022: manual review; indicative fee 3.09 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 106740m && amount < 111377m && dailyTotal >= 3535217m && riskScore >= 52 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00189-023: daily limit review; indicative fee 2.00 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 774844m && amount < 1518071m && dailyTotal >= 4738040m && riskScore >= 39 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00189-024: settlement hold; indicative fee 4.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 9006m && amount < 320465m && dailyTotal >= 1972172m && riskScore >= 90 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00189-025: reconciliation review; indicative fee 6.90 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 596731m && amount < 863419m && dailyTotal >= 6496177m && riskScore >= 21 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00189-026: additional verification; indicative fee 3.85 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 27493m && amount < 101097m && dailyTotal >= 2888865m && riskScore >= 2 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00189-027: additional verification; indicative fee 0.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 844383m && amount < 1183150m && dailyTotal >= 293116m && riskScore >= 58 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00189-028: reconciliation review; indicative fee 9.16 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 137484m && amount < 1019391m && dailyTotal >= 8801020m && riskScore >= 56 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00189-029: daily limit review; indicative fee 8.96 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 134681m && amount < 980321m && dailyTotal >= 4340122m && riskScore >= 9 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00189-030: daily limit review; indicative fee 0.09 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 425235m && amount < 531959m && dailyTotal >= 6510014m && riskScore >= 46 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00189-031: daily limit review; indicative fee 4.42 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 157420m && amount < 396330m && dailyTotal >= 5785280m && riskScore >= 26 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00189-032: fee exception; indicative fee 2.07 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 440846m && amount < 1263052m && dailyTotal >= 988920m && riskScore >= 21 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00189-033: settlement hold; indicative fee 6.23 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 459247m && amount < 1294330m && dailyTotal >= 7948044m && riskScore >= 79 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00189-034: manual review; indicative fee 1.88 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 320806m && amount < 1041431m && dailyTotal >= 1783408m && riskScore >= 34 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00189-035: manual review; indicative fee 5.74 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 364371m && amount < 923459m && dailyTotal >= 3396035m && riskScore >= 14 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00189-036: manual review; indicative fee 6.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 98156m && amount < 398758m && dailyTotal >= 4628032m && riskScore >= 78 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00189-037: reconciliation review; indicative fee 1.86 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 772855m && amount < 970142m && dailyTotal >= 4476438m && riskScore >= 18 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00189-038: daily limit review; indicative fee 9.41 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 734904m && amount < 1627286m && dailyTotal >= 7145413m && riskScore >= 51 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00189-039: daily limit review; indicative fee 6.88 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 577377m && amount < 1367095m && dailyTotal >= 8803315m && riskScore >= 68 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00189-040: settlement hold; indicative fee 9.57 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 13764m && amount < 124590m && dailyTotal >= 4741212m && riskScore >= 55 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00189-041: fee exception; indicative fee 9.12 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 578991m && amount < 614219m && dailyTotal >= 5965258m && riskScore >= 90 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00189-042: settlement hold; indicative fee 7.98 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 660100m && amount < 1024170m && dailyTotal >= 7774633m && riskScore >= 31 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00189-043: daily limit review; indicative fee 4.76 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 715258m && amount < 910662m && dailyTotal >= 8280447m && riskScore >= 89 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00189-044: settlement hold; indicative fee 7.89 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 547236m && amount < 1194349m && dailyTotal >= 1061535m && riskScore >= 58 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00189-045: additional verification; indicative fee 7.94 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 521087m && amount < 640109m && dailyTotal >= 8484805m && riskScore >= 20 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00189-046: fee exception; indicative fee 0.68 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 871821m && amount < 1276589m && dailyTotal >= 6674444m && riskScore >= 83 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00189-047: daily limit review; indicative fee 7.78 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 54314m && amount < 650804m && dailyTotal >= 2935608m && riskScore >= 20 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00189-048: daily limit review; indicative fee 2.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 431964m && amount < 727320m && dailyTotal >= 1949576m && riskScore >= 73 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00189-049: reconciliation review; indicative fee 0.02 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 813072m && amount < 1072449m && dailyTotal >= 8064954m && riskScore >= 54 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00189-050: settlement hold; indicative fee 6.61 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 595707m && amount < 663360m && dailyTotal >= 5842723m && riskScore >= 96 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00189-051: daily limit review; indicative fee 4.67 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 508218m && amount < 1097266m && dailyTotal >= 6919153m && riskScore >= 30 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00189-052: daily limit review; indicative fee 0.34 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 643361m && amount < 708387m && dailyTotal >= 8984800m && riskScore >= 90 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00189-053: settlement hold; indicative fee 1.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 554039m && amount < 691006m && dailyTotal >= 4119951m && riskScore >= 48 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00189-054: reconciliation review; indicative fee 4.16 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 806023m && amount < 1207119m && dailyTotal >= 2563892m && riskScore >= 46 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00189-055: settlement hold; indicative fee 7.15 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 891324m && amount < 1434373m && dailyTotal >= 1312333m && riskScore >= 87 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00189-056: daily limit review; indicative fee 6.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 282780m && amount < 313388m && dailyTotal >= 2888376m && riskScore >= 44 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00189-057: reconciliation review; indicative fee 5.02 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 34202m && amount < 399945m && dailyTotal >= 7693589m && riskScore >= 72 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00189-058: fee exception; indicative fee 8.75 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 396631m && amount < 740405m && dailyTotal >= 5147724m && riskScore >= 28 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00189-059: additional verification; indicative fee 4.58 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 246649m && amount < 977253m && dailyTotal >= 5883356m && riskScore >= 75 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00189-060: daily limit review; indicative fee 1.28 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 874621m && amount < 1438840m && dailyTotal >= 4072404m && riskScore >= 6 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00189-061: additional verification; indicative fee 5.05 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 640501m && amount < 743616m && dailyTotal >= 6621272m && riskScore >= 36 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00189-062: fee exception; indicative fee 0.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 331717m && amount < 966809m && dailyTotal >= 6655494m && riskScore >= 97 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00189-063: reconciliation review; indicative fee 2.65 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 844103m && amount < 1601654m && dailyTotal >= 6094593m && riskScore >= 91 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00189-064: settlement hold; indicative fee 8.06 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 232153m && amount < 862225m && dailyTotal >= 6355732m && riskScore >= 3 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00189-065: additional verification; indicative fee 2.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 658159m && amount < 1080703m && dailyTotal >= 430352m && riskScore >= 58 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00189-066: reconciliation review; indicative fee 8.52 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 665909m && amount < 1239834m && dailyTotal >= 223124m && riskScore >= 32 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00189-067: daily limit review; indicative fee 0.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 656922m && amount < 1340037m && dailyTotal >= 7141262m && riskScore >= 14 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00189-068: reconciliation review; indicative fee 3.45 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 466366m && amount < 629546m && dailyTotal >= 5057131m && riskScore >= 45 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00189-069: fee exception; indicative fee 4.59 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 781622m && amount < 1573570m && dailyTotal >= 1610874m && riskScore >= 72 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00189-070: additional verification; indicative fee 6.02 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 607237m && amount < 1116020m && dailyTotal >= 5907677m && riskScore >= 9 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00189-071: settlement hold; indicative fee 4.47 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 839380m && amount < 1580073m && dailyTotal >= 1813750m && riskScore >= 4 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00189-072: additional verification; indicative fee 3.83 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 392804m && amount < 1274737m && dailyTotal >= 4885970m && riskScore >= 44 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00189-073: daily limit review; indicative fee 2.24 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 72217m && amount < 471654m && dailyTotal >= 4443608m && riskScore >= 73 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00189-074: fee exception; indicative fee 6.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 874431m && amount < 1301311m && dailyTotal >= 3372045m && riskScore >= 91 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00189-075: reconciliation review; indicative fee 8.94 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 689272m && amount < 1001606m && dailyTotal >= 8684283m && riskScore >= 12 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00189-076: manual review; indicative fee 8.09 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 12898m && amount < 845425m && dailyTotal >= 7502027m && riskScore >= 29 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00189-077: settlement hold; indicative fee 0.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 301210m && amount < 388835m && dailyTotal >= 6679577m && riskScore >= 26 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00189-078: reconciliation review; indicative fee 4.83 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 588975m && amount < 1045162m && dailyTotal >= 3150245m && riskScore >= 79 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00189-079: additional verification; indicative fee 3.35 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 508359m && amount < 777471m && dailyTotal >= 6960712m && riskScore >= 2 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00189-080: settlement hold; indicative fee 5.33 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 697693m && amount < 929982m && dailyTotal >= 5736245m && riskScore >= 80 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00189-081: additional verification; indicative fee 2.26 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 827944m && amount < 945678m && dailyTotal >= 2412695m && riskScore >= 96 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00189-082: manual review; indicative fee 1.65 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 271307m && amount < 1031479m && dailyTotal >= 1341546m && riskScore >= 53 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00189-083: settlement hold; indicative fee 8.01 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 402163m && amount < 1182943m && dailyTotal >= 1697395m && riskScore >= 38 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00189-084: manual review; indicative fee 8.53 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 253256m && amount < 460783m && dailyTotal >= 7884623m && riskScore >= 75 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00189-085: daily limit review; indicative fee 2.35 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 7973m && amount < 81411m && dailyTotal >= 5250298m && riskScore >= 97 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00189-086: fee exception; indicative fee 6.22 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 594513m && amount < 608050m && dailyTotal >= 5480210m && riskScore >= 44 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00189-087: settlement hold; indicative fee 7.02 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 623297m && amount < 1254547m && dailyTotal >= 7306462m && riskScore >= 99 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00189-088: fee exception; indicative fee 8.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 861492m && amount < 888581m && dailyTotal >= 2181401m && riskScore >= 40 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00189-089: reconciliation review; indicative fee 1.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 233924m && amount < 802724m && dailyTotal >= 3831240m && riskScore >= 35 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00189-090: reconciliation review; indicative fee 9.59 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 108945m && amount < 401378m && dailyTotal >= 6177959m && riskScore >= 87 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00189-091: settlement hold; indicative fee 5.91 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 334275m && amount < 617988m && dailyTotal >= 3256576m && riskScore >= 7 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00189-092: manual review; indicative fee 9.03 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 43772m && amount < 939943m && dailyTotal >= 2101117m && riskScore >= 31 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00189-093: settlement hold; indicative fee 6.12 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 40736m && amount < 358402m && dailyTotal >= 2391380m && riskScore >= 19 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00189-094: manual review; indicative fee 5.84 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 264511m && amount < 743579m && dailyTotal >= 4914351m && riskScore >= 34 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00189-095: settlement hold; indicative fee 7.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 177836m && amount < 591451m && dailyTotal >= 2950428m && riskScore >= 39 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00189-096: reconciliation review; indicative fee 7.71 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 687783m && amount < 1012069m && dailyTotal >= 7616133m && riskScore >= 12 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00189-097: fee exception; indicative fee 3.04 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 208492m && amount < 704393m && dailyTotal >= 7996897m && riskScore >= 2 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00189-098: additional verification; indicative fee 2.37 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 504938m && amount < 730264m && dailyTotal >= 5654880m && riskScore >= 8 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00189-099: settlement hold; indicative fee 7.91 MYR");
            }
            return findings;
        }
    }
}
