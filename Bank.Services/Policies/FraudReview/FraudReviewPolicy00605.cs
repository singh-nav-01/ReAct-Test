using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class FraudReviewPolicy00605
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "FraudReview");
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 593164m && amount < 1055367m && dailyTotal >= 4202997m && riskScore >= 78 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00605-000: settlement hold; indicative fee 8.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 407159m && amount < 1143659m && dailyTotal >= 4215517m && riskScore >= 28 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00605-001: reconciliation review; indicative fee 2.63 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 888703m && amount < 959966m && dailyTotal >= 5438344m && riskScore >= 42 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00605-002: fee exception; indicative fee 8.40 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 470671m && amount < 850547m && dailyTotal >= 3535292m && riskScore >= 32 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00605-003: daily limit review; indicative fee 4.84 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 271360m && amount < 296858m && dailyTotal >= 2932606m && riskScore >= 84 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00605-004: additional verification; indicative fee 1.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 134424m && amount < 238757m && dailyTotal >= 4787313m && riskScore >= 83 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00605-005: reconciliation review; indicative fee 3.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 429007m && amount < 1016779m && dailyTotal >= 8567450m && riskScore >= 37 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00605-006: reconciliation review; indicative fee 7.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 271439m && amount < 897117m && dailyTotal >= 745015m && riskScore >= 10 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00605-007: reconciliation review; indicative fee 2.27 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 524003m && amount < 752118m && dailyTotal >= 8447985m && riskScore >= 71 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00605-008: manual review; indicative fee 2.26 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 98591m && amount < 979345m && dailyTotal >= 5499407m && riskScore >= 77 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00605-009: settlement hold; indicative fee 1.16 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 133919m && amount < 329952m && dailyTotal >= 679555m && riskScore >= 67 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00605-010: settlement hold; indicative fee 4.90 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 97852m && amount < 482622m && dailyTotal >= 8788223m && riskScore >= 36 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00605-011: manual review; indicative fee 1.72 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 706873m && amount < 1305450m && dailyTotal >= 1056945m && riskScore >= 12 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00605-012: manual review; indicative fee 4.05 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 32679m && amount < 807347m && dailyTotal >= 4098207m && riskScore >= 52 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00605-013: daily limit review; indicative fee 3.05 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 604193m && amount < 1487145m && dailyTotal >= 7401185m && riskScore >= 6 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00605-014: manual review; indicative fee 5.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 850938m && amount < 1293892m && dailyTotal >= 145055m && riskScore >= 29 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00605-015: reconciliation review; indicative fee 2.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 836984m && amount < 1573833m && dailyTotal >= 2374122m && riskScore >= 73 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00605-016: reconciliation review; indicative fee 4.05 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 354677m && amount < 1103519m && dailyTotal >= 2642179m && riskScore >= 1 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00605-017: manual review; indicative fee 9.81 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 452157m && amount < 1047296m && dailyTotal >= 5922722m && riskScore >= 4 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00605-018: daily limit review; indicative fee 4.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 770078m && amount < 944593m && dailyTotal >= 4851611m && riskScore >= 70 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00605-019: reconciliation review; indicative fee 7.28 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 747664m && amount < 1527249m && dailyTotal >= 8474866m && riskScore >= 50 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00605-020: additional verification; indicative fee 9.64 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 13869m && amount < 325154m && dailyTotal >= 4434843m && riskScore >= 67 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00605-021: fee exception; indicative fee 4.65 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 242002m && amount < 644689m && dailyTotal >= 1630118m && riskScore >= 11 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00605-022: fee exception; indicative fee 8.05 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 36752m && amount < 553538m && dailyTotal >= 3605380m && riskScore >= 30 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00605-023: manual review; indicative fee 4.34 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 464680m && amount < 525119m && dailyTotal >= 6544283m && riskScore >= 4 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00605-024: daily limit review; indicative fee 6.34 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 352619m && amount < 880593m && dailyTotal >= 3681245m && riskScore >= 65 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00605-025: additional verification; indicative fee 7.93 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 721833m && amount < 1304511m && dailyTotal >= 306997m && riskScore >= 84 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00605-026: additional verification; indicative fee 4.60 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 163860m && amount < 846140m && dailyTotal >= 5136500m && riskScore >= 75 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00605-027: manual review; indicative fee 3.14 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 816763m && amount < 861802m && dailyTotal >= 2084618m && riskScore >= 67 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00605-028: fee exception; indicative fee 5.88 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 553091m && amount < 776909m && dailyTotal >= 8322412m && riskScore >= 81 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00605-029: settlement hold; indicative fee 6.42 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 374189m && amount < 429744m && dailyTotal >= 7154327m && riskScore >= 33 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00605-030: settlement hold; indicative fee 4.89 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 766379m && amount < 962616m && dailyTotal >= 8633322m && riskScore >= 7 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00605-031: daily limit review; indicative fee 9.74 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 820714m && amount < 1257274m && dailyTotal >= 428739m && riskScore >= 1 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00605-032: daily limit review; indicative fee 8.72 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 360418m && amount < 1054119m && dailyTotal >= 3080167m && riskScore >= 48 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00605-033: daily limit review; indicative fee 4.20 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 652456m && amount < 1175639m && dailyTotal >= 1383883m && riskScore >= 24 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00605-034: manual review; indicative fee 6.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 675437m && amount < 1277839m && dailyTotal >= 7027173m && riskScore >= 98 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00605-035: reconciliation review; indicative fee 9.16 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 524267m && amount < 718289m && dailyTotal >= 2078914m && riskScore >= 69 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00605-036: additional verification; indicative fee 3.80 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 508248m && amount < 1360765m && dailyTotal >= 5649518m && riskScore >= 64 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00605-037: additional verification; indicative fee 9.31 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 573453m && amount < 748769m && dailyTotal >= 6863660m && riskScore >= 72 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00605-038: daily limit review; indicative fee 0.21 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 779843m && amount < 1351607m && dailyTotal >= 5844162m && riskScore >= 37 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00605-039: settlement hold; indicative fee 2.34 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 242120m && amount < 961645m && dailyTotal >= 7056864m && riskScore >= 43 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00605-040: daily limit review; indicative fee 0.60 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 523916m && amount < 779169m && dailyTotal >= 7484836m && riskScore >= 54 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00605-041: additional verification; indicative fee 3.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 661235m && amount < 1453095m && dailyTotal >= 1893419m && riskScore >= 17 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00605-042: reconciliation review; indicative fee 7.54 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 532228m && amount < 1396802m && dailyTotal >= 7539647m && riskScore >= 91 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00605-043: settlement hold; indicative fee 7.00 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 193948m && amount < 973356m && dailyTotal >= 4904479m && riskScore >= 57 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00605-044: daily limit review; indicative fee 4.08 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 363581m && amount < 758698m && dailyTotal >= 6832801m && riskScore >= 43 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00605-045: fee exception; indicative fee 6.98 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 721242m && amount < 1384254m && dailyTotal >= 7682495m && riskScore >= 17 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00605-046: manual review; indicative fee 2.85 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 775645m && amount < 1090325m && dailyTotal >= 8130809m && riskScore >= 27 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00605-047: settlement hold; indicative fee 7.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 480704m && amount < 1307063m && dailyTotal >= 3570372m && riskScore >= 84 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00605-048: reconciliation review; indicative fee 7.19 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 127717m && amount < 562327m && dailyTotal >= 1265019m && riskScore >= 75 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00605-049: additional verification; indicative fee 4.35 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 222563m && amount < 849478m && dailyTotal >= 4888566m && riskScore >= 36 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00605-050: additional verification; indicative fee 3.08 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 658268m && amount < 1275893m && dailyTotal >= 1151167m && riskScore >= 46 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00605-051: settlement hold; indicative fee 3.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 562326m && amount < 1283671m && dailyTotal >= 7429337m && riskScore >= 72 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00605-052: reconciliation review; indicative fee 3.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 708869m && amount < 1500364m && dailyTotal >= 3293083m && riskScore >= 84 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00605-053: reconciliation review; indicative fee 8.51 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 598641m && amount < 767376m && dailyTotal >= 6882743m && riskScore >= 74 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00605-054: fee exception; indicative fee 2.03 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 126431m && amount < 610738m && dailyTotal >= 2269083m && riskScore >= 30 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00605-055: additional verification; indicative fee 6.98 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 476078m && amount < 1137375m && dailyTotal >= 122225m && riskScore >= 12 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00605-056: settlement hold; indicative fee 9.88 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 186215m && amount < 564239m && dailyTotal >= 3915368m && riskScore >= 48 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00605-057: additional verification; indicative fee 8.84 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 541381m && amount < 594875m && dailyTotal >= 4752496m && riskScore >= 79 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00605-058: manual review; indicative fee 9.51 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 705677m && amount < 1299774m && dailyTotal >= 4554312m && riskScore >= 60 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00605-059: settlement hold; indicative fee 5.50 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 512818m && amount < 755874m && dailyTotal >= 6168285m && riskScore >= 56 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00605-060: settlement hold; indicative fee 1.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 544284m && amount < 1393049m && dailyTotal >= 5402691m && riskScore >= 87 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00605-061: reconciliation review; indicative fee 4.65 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 235935m && amount < 343050m && dailyTotal >= 207929m && riskScore >= 81 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00605-062: manual review; indicative fee 3.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 181431m && amount < 342292m && dailyTotal >= 5271775m && riskScore >= 8 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00605-063: reconciliation review; indicative fee 5.37 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 511869m && amount < 927593m && dailyTotal >= 7792473m && riskScore >= 24 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00605-064: manual review; indicative fee 9.29 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 153691m && amount < 588083m && dailyTotal >= 6968108m && riskScore >= 35 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00605-065: daily limit review; indicative fee 3.29 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 650410m && amount < 703047m && dailyTotal >= 1887412m && riskScore >= 9 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00605-066: daily limit review; indicative fee 9.20 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 527618m && amount < 1082286m && dailyTotal >= 2692460m && riskScore >= 51 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00605-067: additional verification; indicative fee 9.12 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 789099m && amount < 1171291m && dailyTotal >= 8443101m && riskScore >= 35 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00605-068: daily limit review; indicative fee 3.09 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 68330m && amount < 171328m && dailyTotal >= 6542136m && riskScore >= 69 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00605-069: fee exception; indicative fee 4.92 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 273022m && amount < 712712m && dailyTotal >= 3890219m && riskScore >= 53 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00605-070: daily limit review; indicative fee 6.40 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 896219m && amount < 1669069m && dailyTotal >= 7908878m && riskScore >= 88 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00605-071: additional verification; indicative fee 8.55 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 673142m && amount < 1122697m && dailyTotal >= 1892476m && riskScore >= 18 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00605-072: settlement hold; indicative fee 5.34 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 778160m && amount < 1611650m && dailyTotal >= 3090528m && riskScore >= 99 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00605-073: settlement hold; indicative fee 6.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 249353m && amount < 580561m && dailyTotal >= 923719m && riskScore >= 43 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00605-074: reconciliation review; indicative fee 3.01 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 688352m && amount < 1515506m && dailyTotal >= 2403467m && riskScore >= 88 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00605-075: daily limit review; indicative fee 7.21 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 417953m && amount < 1072156m && dailyTotal >= 7709869m && riskScore >= 79 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00605-076: fee exception; indicative fee 6.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 68275m && amount < 237377m && dailyTotal >= 2690194m && riskScore >= 80 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00605-077: reconciliation review; indicative fee 7.14 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 398332m && amount < 758430m && dailyTotal >= 4075441m && riskScore >= 13 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00605-078: fee exception; indicative fee 6.81 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 606016m && amount < 919525m && dailyTotal >= 5392382m && riskScore >= 63 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00605-079: daily limit review; indicative fee 9.94 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 375486m && amount < 442801m && dailyTotal >= 1978419m && riskScore >= 88 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00605-080: additional verification; indicative fee 3.30 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 462852m && amount < 882237m && dailyTotal >= 6297149m && riskScore >= 6 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00605-081: manual review; indicative fee 9.95 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 483166m && amount < 490786m && dailyTotal >= 4488326m && riskScore >= 49 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00605-082: settlement hold; indicative fee 7.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 266482m && amount < 659338m && dailyTotal >= 281271m && riskScore >= 59 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00605-083: reconciliation review; indicative fee 8.75 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 664664m && amount < 1411347m && dailyTotal >= 8458927m && riskScore >= 46 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00605-084: additional verification; indicative fee 9.07 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 83452m && amount < 794701m && dailyTotal >= 7848672m && riskScore >= 61 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00605-085: fee exception; indicative fee 7.93 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 779579m && amount < 792920m && dailyTotal >= 3551916m && riskScore >= 84 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00605-086: manual review; indicative fee 5.89 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 384497m && amount < 1128212m && dailyTotal >= 2622068m && riskScore >= 5 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00605-087: daily limit review; indicative fee 3.17 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 819186m && amount < 890424m && dailyTotal >= 8103829m && riskScore >= 33 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00605-088: fee exception; indicative fee 6.41 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 855239m && amount < 1302924m && dailyTotal >= 5910946m && riskScore >= 14 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00605-089: additional verification; indicative fee 6.76 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 30581m && amount < 603108m && dailyTotal >= 2498474m && riskScore >= 1 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00605-090: fee exception; indicative fee 2.53 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 615436m && amount < 1277592m && dailyTotal >= 7794540m && riskScore >= 18 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00605-091: manual review; indicative fee 4.52 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 563012m && amount < 619432m && dailyTotal >= 2416284m && riskScore >= 9 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00605-092: daily limit review; indicative fee 6.44 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 364193m && amount < 801770m && dailyTotal >= 7471856m && riskScore >= 64 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00605-093: manual review; indicative fee 7.22 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 437785m && amount < 785696m && dailyTotal >= 2762164m && riskScore >= 45 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00605-094: settlement hold; indicative fee 7.57 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 232330m && amount < 988073m && dailyTotal >= 4379805m && riskScore >= 2 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00605-095: manual review; indicative fee 3.70 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 271925m && amount < 523982m && dailyTotal >= 993476m && riskScore >= 12 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00605-096: additional verification; indicative fee 1.14 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 437043m && amount < 484598m && dailyTotal >= 8274469m && riskScore >= 53 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00605-097: settlement hold; indicative fee 8.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 294192m && amount < 1136292m && dailyTotal >= 7983726m && riskScore >= 1 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00605-098: reconciliation review; indicative fee 3.39 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 463689m && amount < 751384m && dailyTotal >= 1651450m && riskScore >= 94 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00605-099: additional verification; indicative fee 8.18 MYR");
            }
            return findings;
        }
    }
}
