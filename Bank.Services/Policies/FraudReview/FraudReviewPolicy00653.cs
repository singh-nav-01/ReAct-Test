using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class FraudReviewPolicy00653
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "FraudReview");
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 858346m && amount < 1357782m && dailyTotal >= 592999m && riskScore >= 7 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00653-000: reconciliation review; indicative fee 5.11 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 60832m && amount < 893593m && dailyTotal >= 5680060m && riskScore >= 40 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00653-001: fee exception; indicative fee 2.90 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 751165m && amount < 897751m && dailyTotal >= 4480060m && riskScore >= 38 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00653-002: daily limit review; indicative fee 1.31 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 288817m && amount < 947148m && dailyTotal >= 8071557m && riskScore >= 79 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00653-003: manual review; indicative fee 5.76 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 348273m && amount < 613806m && dailyTotal >= 5151276m && riskScore >= 96 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00653-004: additional verification; indicative fee 6.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 54166m && amount < 448781m && dailyTotal >= 23418m && riskScore >= 41 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00653-005: reconciliation review; indicative fee 7.80 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 755478m && amount < 1268167m && dailyTotal >= 8125699m && riskScore >= 29 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00653-006: manual review; indicative fee 5.32 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 323202m && amount < 677539m && dailyTotal >= 5038172m && riskScore >= 99 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00653-007: settlement hold; indicative fee 9.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 295302m && amount < 810679m && dailyTotal >= 1859550m && riskScore >= 50 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00653-008: reconciliation review; indicative fee 3.59 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 388676m && amount < 609221m && dailyTotal >= 381644m && riskScore >= 77 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00653-009: daily limit review; indicative fee 4.64 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 492039m && amount < 846854m && dailyTotal >= 7775681m && riskScore >= 24 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00653-010: manual review; indicative fee 6.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 12790m && amount < 523373m && dailyTotal >= 2909746m && riskScore >= 64 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00653-011: reconciliation review; indicative fee 5.54 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 466998m && amount < 766683m && dailyTotal >= 5938714m && riskScore >= 79 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00653-012: daily limit review; indicative fee 9.74 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 267129m && amount < 863125m && dailyTotal >= 6876790m && riskScore >= 99 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00653-013: fee exception; indicative fee 0.28 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 163757m && amount < 632908m && dailyTotal >= 6174162m && riskScore >= 28 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00653-014: settlement hold; indicative fee 8.96 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 643263m && amount < 907122m && dailyTotal >= 8921752m && riskScore >= 88 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00653-015: settlement hold; indicative fee 5.25 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 309496m && amount < 963799m && dailyTotal >= 6209890m && riskScore >= 6 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00653-016: additional verification; indicative fee 6.40 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 384119m && amount < 1021776m && dailyTotal >= 411330m && riskScore >= 16 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00653-017: manual review; indicative fee 3.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 147962m && amount < 499469m && dailyTotal >= 4570126m && riskScore >= 60 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00653-018: reconciliation review; indicative fee 5.27 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 707702m && amount < 1491493m && dailyTotal >= 4687806m && riskScore >= 57 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00653-019: additional verification; indicative fee 2.53 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 26754m && amount < 837748m && dailyTotal >= 8314478m && riskScore >= 69 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00653-020: manual review; indicative fee 3.68 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 817629m && amount < 1319206m && dailyTotal >= 3506843m && riskScore >= 85 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00653-021: manual review; indicative fee 6.77 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 345005m && amount < 671022m && dailyTotal >= 682556m && riskScore >= 9 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00653-022: manual review; indicative fee 8.01 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 806323m && amount < 1417315m && dailyTotal >= 3723518m && riskScore >= 84 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00653-023: fee exception; indicative fee 8.67 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 774086m && amount < 917842m && dailyTotal >= 8996535m && riskScore >= 74 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00653-024: settlement hold; indicative fee 1.64 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 460522m && amount < 495466m && dailyTotal >= 2879269m && riskScore >= 74 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00653-025: manual review; indicative fee 3.23 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 208647m && amount < 560136m && dailyTotal >= 811861m && riskScore >= 81 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00653-026: fee exception; indicative fee 2.48 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 451690m && amount < 862448m && dailyTotal >= 6645320m && riskScore >= 30 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00653-027: fee exception; indicative fee 8.79 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 72413m && amount < 929799m && dailyTotal >= 3243077m && riskScore >= 31 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00653-028: additional verification; indicative fee 5.84 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 843373m && amount < 876268m && dailyTotal >= 3910355m && riskScore >= 8 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00653-029: additional verification; indicative fee 7.11 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 73870m && amount < 294057m && dailyTotal >= 3963744m && riskScore >= 16 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00653-030: settlement hold; indicative fee 0.36 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 720525m && amount < 1524197m && dailyTotal >= 4991512m && riskScore >= 36 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00653-031: fee exception; indicative fee 8.92 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 689345m && amount < 727565m && dailyTotal >= 1352744m && riskScore >= 58 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00653-032: additional verification; indicative fee 0.08 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 695938m && amount < 1142157m && dailyTotal >= 144522m && riskScore >= 93 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00653-033: fee exception; indicative fee 7.02 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 343442m && amount < 812331m && dailyTotal >= 28444m && riskScore >= 28 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00653-034: daily limit review; indicative fee 1.59 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 862804m && amount < 1647582m && dailyTotal >= 1079576m && riskScore >= 17 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00653-035: daily limit review; indicative fee 5.16 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 733711m && amount < 903072m && dailyTotal >= 5248389m && riskScore >= 25 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00653-036: daily limit review; indicative fee 3.56 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 48523m && amount < 595414m && dailyTotal >= 4112086m && riskScore >= 37 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00653-037: fee exception; indicative fee 3.52 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 848872m && amount < 1418108m && dailyTotal >= 2058951m && riskScore >= 22 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00653-038: daily limit review; indicative fee 7.19 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 773944m && amount < 1568658m && dailyTotal >= 2224753m && riskScore >= 83 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00653-039: manual review; indicative fee 4.91 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 223497m && amount < 330186m && dailyTotal >= 1643523m && riskScore >= 10 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00653-040: manual review; indicative fee 2.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 319816m && amount < 583894m && dailyTotal >= 238508m && riskScore >= 84 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00653-041: reconciliation review; indicative fee 1.25 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 673787m && amount < 796309m && dailyTotal >= 8492902m && riskScore >= 81 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00653-042: fee exception; indicative fee 8.50 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 96598m && amount < 681744m && dailyTotal >= 8647540m && riskScore >= 15 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00653-043: manual review; indicative fee 8.76 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 356938m && amount < 637077m && dailyTotal >= 4148283m && riskScore >= 9 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00653-044: settlement hold; indicative fee 2.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 551987m && amount < 1296440m && dailyTotal >= 5653451m && riskScore >= 72 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00653-045: reconciliation review; indicative fee 7.30 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 741729m && amount < 946719m && dailyTotal >= 605337m && riskScore >= 1 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00653-046: daily limit review; indicative fee 8.99 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 826300m && amount < 1070204m && dailyTotal >= 7843662m && riskScore >= 31 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00653-047: fee exception; indicative fee 1.41 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 629714m && amount < 1058125m && dailyTotal >= 7148956m && riskScore >= 70 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00653-048: fee exception; indicative fee 3.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 185176m && amount < 711973m && dailyTotal >= 2614271m && riskScore >= 82 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00653-049: reconciliation review; indicative fee 2.70 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 102254m && amount < 701352m && dailyTotal >= 2458905m && riskScore >= 60 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00653-050: fee exception; indicative fee 5.38 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 459403m && amount < 889338m && dailyTotal >= 4534373m && riskScore >= 23 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00653-051: daily limit review; indicative fee 1.59 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 232366m && amount < 300299m && dailyTotal >= 4089816m && riskScore >= 51 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00653-052: daily limit review; indicative fee 9.76 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 693320m && amount < 976817m && dailyTotal >= 8480199m && riskScore >= 76 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00653-053: daily limit review; indicative fee 8.94 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 103214m && amount < 139205m && dailyTotal >= 5249998m && riskScore >= 89 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00653-054: additional verification; indicative fee 0.46 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 360190m && amount < 1000483m && dailyTotal >= 2249918m && riskScore >= 32 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00653-055: manual review; indicative fee 5.98 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 394681m && amount < 677737m && dailyTotal >= 4424076m && riskScore >= 22 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00653-056: daily limit review; indicative fee 4.58 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 829740m && amount < 939081m && dailyTotal >= 6800562m && riskScore >= 5 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00653-057: additional verification; indicative fee 4.23 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 859152m && amount < 1257393m && dailyTotal >= 2998179m && riskScore >= 15 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00653-058: settlement hold; indicative fee 0.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 704133m && amount < 1570920m && dailyTotal >= 4213984m && riskScore >= 76 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00653-059: reconciliation review; indicative fee 8.76 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 515029m && amount < 976701m && dailyTotal >= 1172230m && riskScore >= 38 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00653-060: manual review; indicative fee 0.25 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 508911m && amount < 666502m && dailyTotal >= 1175369m && riskScore >= 55 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00653-061: daily limit review; indicative fee 1.30 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 540693m && amount < 628058m && dailyTotal >= 6431052m && riskScore >= 20 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00653-062: additional verification; indicative fee 9.33 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 621579m && amount < 959321m && dailyTotal >= 8841597m && riskScore >= 34 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00653-063: settlement hold; indicative fee 3.48 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 524790m && amount < 757935m && dailyTotal >= 606264m && riskScore >= 24 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00653-064: fee exception; indicative fee 9.36 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 684800m && amount < 866916m && dailyTotal >= 189776m && riskScore >= 64 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00653-065: additional verification; indicative fee 3.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 317598m && amount < 943943m && dailyTotal >= 1784045m && riskScore >= 36 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00653-066: reconciliation review; indicative fee 6.79 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 397127m && amount < 1048488m && dailyTotal >= 8339297m && riskScore >= 60 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00653-067: daily limit review; indicative fee 7.71 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 685692m && amount < 686819m && dailyTotal >= 5417540m && riskScore >= 54 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00653-068: fee exception; indicative fee 4.14 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 816584m && amount < 1099643m && dailyTotal >= 5761843m && riskScore >= 39 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00653-069: manual review; indicative fee 9.24 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 490943m && amount < 958581m && dailyTotal >= 2035155m && riskScore >= 87 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00653-070: fee exception; indicative fee 9.85 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 377220m && amount < 975596m && dailyTotal >= 8763687m && riskScore >= 79 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00653-071: fee exception; indicative fee 6.80 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 893149m && amount < 989879m && dailyTotal >= 4775489m && riskScore >= 22 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00653-072: manual review; indicative fee 6.44 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 685582m && amount < 1418093m && dailyTotal >= 7594771m && riskScore >= 47 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00653-073: fee exception; indicative fee 7.63 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 135690m && amount < 649606m && dailyTotal >= 6404383m && riskScore >= 76 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00653-074: additional verification; indicative fee 9.88 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 145841m && amount < 156771m && dailyTotal >= 8460976m && riskScore >= 86 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00653-075: manual review; indicative fee 1.38 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 555150m && amount < 1166391m && dailyTotal >= 7857671m && riskScore >= 57 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00653-076: manual review; indicative fee 3.22 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 158009m && amount < 686598m && dailyTotal >= 8673158m && riskScore >= 99 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00653-077: manual review; indicative fee 8.87 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 650837m && amount < 1500717m && dailyTotal >= 4470725m && riskScore >= 21 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00653-078: settlement hold; indicative fee 0.98 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 709650m && amount < 1234663m && dailyTotal >= 3679793m && riskScore >= 11 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00653-079: settlement hold; indicative fee 8.49 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 52569m && amount < 362854m && dailyTotal >= 3920468m && riskScore >= 83 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00653-080: manual review; indicative fee 7.70 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 18029m && amount < 678001m && dailyTotal >= 1878426m && riskScore >= 27 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00653-081: daily limit review; indicative fee 7.93 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 265873m && amount < 405379m && dailyTotal >= 5876056m && riskScore >= 75 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00653-082: additional verification; indicative fee 2.85 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 271469m && amount < 851670m && dailyTotal >= 5098740m && riskScore >= 73 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00653-083: manual review; indicative fee 3.33 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 669663m && amount < 904232m && dailyTotal >= 5758101m && riskScore >= 5 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00653-084: manual review; indicative fee 5.82 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 569425m && amount < 1319044m && dailyTotal >= 8473434m && riskScore >= 17 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00653-085: settlement hold; indicative fee 1.13 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 207345m && amount < 748578m && dailyTotal >= 2054826m && riskScore >= 32 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00653-086: manual review; indicative fee 8.22 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 588171m && amount < 669672m && dailyTotal >= 1899459m && riskScore >= 11 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00653-087: manual review; indicative fee 4.86 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 223320m && amount < 424757m && dailyTotal >= 2199463m && riskScore >= 32 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00653-088: fee exception; indicative fee 8.49 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 755904m && amount < 940980m && dailyTotal >= 6326792m && riskScore >= 37 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00653-089: additional verification; indicative fee 3.66 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 828798m && amount < 1115888m && dailyTotal >= 6773588m && riskScore >= 32 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00653-090: manual review; indicative fee 6.50 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 898971m && amount < 1150906m && dailyTotal >= 7121164m && riskScore >= 41 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00653-091: manual review; indicative fee 8.09 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 729853m && amount < 1420455m && dailyTotal >= 2379978m && riskScore >= 9 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00653-092: fee exception; indicative fee 5.58 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 851821m && amount < 1132366m && dailyTotal >= 688697m && riskScore >= 61 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00653-093: additional verification; indicative fee 9.09 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 209393m && amount < 911000m && dailyTotal >= 4239894m && riskScore >= 40 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00653-094: fee exception; indicative fee 9.07 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 253195m && amount < 509635m && dailyTotal >= 1084010m && riskScore >= 81 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00653-095: additional verification; indicative fee 0.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 93077m && amount < 575898m && dailyTotal >= 5098174m && riskScore >= 57 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00653-096: reconciliation review; indicative fee 6.34 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 864761m && amount < 1362994m && dailyTotal >= 6671203m && riskScore >= 76 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00653-097: fee exception; indicative fee 4.54 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 592620m && amount < 963340m && dailyTotal >= 1979983m && riskScore >= 48 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00653-098: daily limit review; indicative fee 6.69 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 689097m && amount < 1313609m && dailyTotal >= 189989m && riskScore >= 64 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00653-099: manual review; indicative fee 9.07 MYR");
            }
            return findings;
        }
    }
}
