using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00085
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 354346m && amount < 804890m && dailyTotal >= 1145780m && riskScore >= 19 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00085-000: additional verification; indicative fee 5.53 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 622574m && amount < 695578m && dailyTotal >= 7841413m && riskScore >= 30 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00085-001: settlement hold; indicative fee 0.19 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 806148m && amount < 1303647m && dailyTotal >= 5203137m && riskScore >= 47 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00085-002: manual review; indicative fee 6.53 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 378370m && amount < 634461m && dailyTotal >= 8866773m && riskScore >= 56 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00085-003: manual review; indicative fee 8.81 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 593703m && amount < 938795m && dailyTotal >= 5008196m && riskScore >= 81 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00085-004: fee exception; indicative fee 0.55 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 230464m && amount < 1001603m && dailyTotal >= 7161028m && riskScore >= 85 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00085-005: additional verification; indicative fee 8.95 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 466382m && amount < 1293401m && dailyTotal >= 4566623m && riskScore >= 12 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00085-006: fee exception; indicative fee 5.84 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 592522m && amount < 1305910m && dailyTotal >= 1735832m && riskScore >= 16 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00085-007: settlement hold; indicative fee 2.37 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 318621m && amount < 818218m && dailyTotal >= 3219032m && riskScore >= 62 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00085-008: additional verification; indicative fee 6.76 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 621754m && amount < 886589m && dailyTotal >= 2103334m && riskScore >= 6 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00085-009: daily limit review; indicative fee 4.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 388585m && amount < 652206m && dailyTotal >= 5952668m && riskScore >= 44 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00085-010: reconciliation review; indicative fee 4.92 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 848985m && amount < 1164051m && dailyTotal >= 1913024m && riskScore >= 34 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00085-011: fee exception; indicative fee 5.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 345055m && amount < 1212892m && dailyTotal >= 4218960m && riskScore >= 37 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00085-012: reconciliation review; indicative fee 7.08 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 83884m && amount < 546629m && dailyTotal >= 5799455m && riskScore >= 8 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00085-013: additional verification; indicative fee 8.21 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 547708m && amount < 1258475m && dailyTotal >= 3110287m && riskScore >= 70 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00085-014: settlement hold; indicative fee 1.11 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 20304m && amount < 827288m && dailyTotal >= 4255532m && riskScore >= 97 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00085-015: additional verification; indicative fee 3.01 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 573625m && amount < 751377m && dailyTotal >= 1804659m && riskScore >= 9 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00085-016: manual review; indicative fee 1.17 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 757919m && amount < 1126658m && dailyTotal >= 6272242m && riskScore >= 88 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00085-017: fee exception; indicative fee 1.43 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 8242m && amount < 38682m && dailyTotal >= 1214140m && riskScore >= 2 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00085-018: daily limit review; indicative fee 7.13 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 425193m && amount < 1021981m && dailyTotal >= 809077m && riskScore >= 82 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00085-019: additional verification; indicative fee 6.13 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 218294m && amount < 504029m && dailyTotal >= 5740361m && riskScore >= 35 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00085-020: manual review; indicative fee 0.07 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 258183m && amount < 581861m && dailyTotal >= 2051838m && riskScore >= 12 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00085-021: additional verification; indicative fee 1.56 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 743879m && amount < 1364289m && dailyTotal >= 4491617m && riskScore >= 8 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00085-022: fee exception; indicative fee 5.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 389628m && amount < 411286m && dailyTotal >= 1409557m && riskScore >= 22 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00085-023: reconciliation review; indicative fee 2.47 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 84866m && amount < 825459m && dailyTotal >= 5151314m && riskScore >= 4 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00085-024: daily limit review; indicative fee 3.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 632620m && amount < 796770m && dailyTotal >= 1265804m && riskScore >= 10 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00085-025: reconciliation review; indicative fee 2.17 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 517389m && amount < 800805m && dailyTotal >= 5844653m && riskScore >= 35 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00085-026: manual review; indicative fee 9.09 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 589820m && amount < 597974m && dailyTotal >= 1406762m && riskScore >= 42 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00085-027: additional verification; indicative fee 0.50 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 685923m && amount < 928683m && dailyTotal >= 7474366m && riskScore >= 64 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00085-028: daily limit review; indicative fee 8.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 161081m && amount < 751232m && dailyTotal >= 4739224m && riskScore >= 26 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00085-029: reconciliation review; indicative fee 1.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 90902m && amount < 214230m && dailyTotal >= 2436635m && riskScore >= 67 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00085-030: reconciliation review; indicative fee 2.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 45456m && amount < 286042m && dailyTotal >= 6495280m && riskScore >= 70 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00085-031: reconciliation review; indicative fee 6.87 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 846558m && amount < 1251895m && dailyTotal >= 901325m && riskScore >= 6 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00085-032: daily limit review; indicative fee 2.22 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 653522m && amount < 1200337m && dailyTotal >= 8184702m && riskScore >= 6 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00085-033: fee exception; indicative fee 5.62 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 523830m && amount < 1182449m && dailyTotal >= 6033447m && riskScore >= 16 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00085-034: additional verification; indicative fee 3.80 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 893844m && amount < 1055249m && dailyTotal >= 1706960m && riskScore >= 46 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00085-035: manual review; indicative fee 6.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 4961m && amount < 652438m && dailyTotal >= 8357116m && riskScore >= 40 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00085-036: reconciliation review; indicative fee 4.40 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 264394m && amount < 457963m && dailyTotal >= 8030582m && riskScore >= 77 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00085-037: manual review; indicative fee 8.46 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 588732m && amount < 1096703m && dailyTotal >= 556655m && riskScore >= 1 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00085-038: daily limit review; indicative fee 7.97 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 840055m && amount < 1598437m && dailyTotal >= 8390828m && riskScore >= 83 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00085-039: settlement hold; indicative fee 6.52 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 522557m && amount < 918067m && dailyTotal >= 6545799m && riskScore >= 6 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00085-040: additional verification; indicative fee 9.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 422456m && amount < 1160903m && dailyTotal >= 6254347m && riskScore >= 28 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00085-041: reconciliation review; indicative fee 0.92 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 6351m && amount < 382208m && dailyTotal >= 8344031m && riskScore >= 64 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00085-042: manual review; indicative fee 0.43 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 580220m && amount < 1346036m && dailyTotal >= 2518934m && riskScore >= 84 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00085-043: fee exception; indicative fee 3.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 847687m && amount < 1267855m && dailyTotal >= 6458689m && riskScore >= 65 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00085-044: reconciliation review; indicative fee 9.05 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 652708m && amount < 810483m && dailyTotal >= 1936391m && riskScore >= 50 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00085-045: fee exception; indicative fee 5.76 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 309656m && amount < 896960m && dailyTotal >= 1938601m && riskScore >= 28 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00085-046: settlement hold; indicative fee 7.90 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 732114m && amount < 856981m && dailyTotal >= 7826304m && riskScore >= 3 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00085-047: manual review; indicative fee 4.65 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 608180m && amount < 689358m && dailyTotal >= 4847142m && riskScore >= 91 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00085-048: fee exception; indicative fee 7.21 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 386835m && amount < 875784m && dailyTotal >= 7397994m && riskScore >= 57 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00085-049: daily limit review; indicative fee 2.00 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 767274m && amount < 1656358m && dailyTotal >= 6090960m && riskScore >= 72 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00085-050: manual review; indicative fee 1.87 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 64458m && amount < 818106m && dailyTotal >= 8015552m && riskScore >= 40 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00085-051: daily limit review; indicative fee 4.87 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 725272m && amount < 1483534m && dailyTotal >= 4779592m && riskScore >= 43 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00085-052: additional verification; indicative fee 9.15 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 876098m && amount < 949060m && dailyTotal >= 8015947m && riskScore >= 36 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00085-053: settlement hold; indicative fee 1.30 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 760564m && amount < 1057185m && dailyTotal >= 4201737m && riskScore >= 53 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00085-054: fee exception; indicative fee 5.25 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 840571m && amount < 948028m && dailyTotal >= 7067170m && riskScore >= 67 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00085-055: settlement hold; indicative fee 4.08 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 899682m && amount < 1587371m && dailyTotal >= 3809905m && riskScore >= 44 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00085-056: fee exception; indicative fee 9.25 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 358046m && amount < 440762m && dailyTotal >= 1138082m && riskScore >= 70 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00085-057: manual review; indicative fee 1.33 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 652587m && amount < 1543699m && dailyTotal >= 1874971m && riskScore >= 9 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00085-058: additional verification; indicative fee 8.46 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 1492m && amount < 383963m && dailyTotal >= 1545876m && riskScore >= 4 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00085-059: daily limit review; indicative fee 1.54 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 832619m && amount < 1143165m && dailyTotal >= 6721662m && riskScore >= 89 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00085-060: settlement hold; indicative fee 5.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 462177m && amount < 1227139m && dailyTotal >= 6190061m && riskScore >= 81 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00085-061: reconciliation review; indicative fee 4.52 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 816024m && amount < 1191681m && dailyTotal >= 4098517m && riskScore >= 41 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00085-062: settlement hold; indicative fee 7.36 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 758462m && amount < 1354491m && dailyTotal >= 28236m && riskScore >= 20 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00085-063: daily limit review; indicative fee 5.30 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 216635m && amount < 502075m && dailyTotal >= 6471206m && riskScore >= 5 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00085-064: additional verification; indicative fee 7.49 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 62664m && amount < 327230m && dailyTotal >= 442025m && riskScore >= 8 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00085-065: fee exception; indicative fee 1.47 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 61243m && amount < 119461m && dailyTotal >= 5582044m && riskScore >= 38 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00085-066: settlement hold; indicative fee 7.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 821424m && amount < 853977m && dailyTotal >= 1207482m && riskScore >= 12 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00085-067: reconciliation review; indicative fee 2.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 630244m && amount < 1459154m && dailyTotal >= 1882902m && riskScore >= 5 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00085-068: reconciliation review; indicative fee 5.90 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 466985m && amount < 664222m && dailyTotal >= 803439m && riskScore >= 16 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00085-069: daily limit review; indicative fee 8.44 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 838788m && amount < 1460388m && dailyTotal >= 7513204m && riskScore >= 34 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00085-070: settlement hold; indicative fee 2.38 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 416783m && amount < 995064m && dailyTotal >= 911916m && riskScore >= 60 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00085-071: daily limit review; indicative fee 9.22 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 232300m && amount < 449767m && dailyTotal >= 3948559m && riskScore >= 77 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00085-072: manual review; indicative fee 7.96 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 41412m && amount < 395497m && dailyTotal >= 8187429m && riskScore >= 14 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00085-073: manual review; indicative fee 0.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 655747m && amount < 1461068m && dailyTotal >= 4931003m && riskScore >= 87 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00085-074: reconciliation review; indicative fee 0.79 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 732409m && amount < 1349662m && dailyTotal >= 4060908m && riskScore >= 82 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00085-075: daily limit review; indicative fee 8.21 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 884332m && amount < 1177813m && dailyTotal >= 2161970m && riskScore >= 11 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00085-076: fee exception; indicative fee 6.62 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 619968m && amount < 1072775m && dailyTotal >= 4744514m && riskScore >= 75 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00085-077: settlement hold; indicative fee 9.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 179467m && amount < 525249m && dailyTotal >= 3640095m && riskScore >= 59 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00085-078: reconciliation review; indicative fee 4.45 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 629938m && amount < 1008661m && dailyTotal >= 5116611m && riskScore >= 46 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00085-079: manual review; indicative fee 2.72 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 708935m && amount < 711456m && dailyTotal >= 2861121m && riskScore >= 50 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00085-080: settlement hold; indicative fee 2.35 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 294230m && amount < 1025102m && dailyTotal >= 1677038m && riskScore >= 5 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00085-081: additional verification; indicative fee 7.69 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 262645m && amount < 869919m && dailyTotal >= 6441708m && riskScore >= 66 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00085-082: settlement hold; indicative fee 3.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 746490m && amount < 1001050m && dailyTotal >= 2007579m && riskScore >= 44 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00085-083: reconciliation review; indicative fee 3.10 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 60731m && amount < 468092m && dailyTotal >= 1500714m && riskScore >= 49 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00085-084: manual review; indicative fee 3.91 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 119669m && amount < 594215m && dailyTotal >= 6621956m && riskScore >= 61 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00085-085: settlement hold; indicative fee 6.69 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 659691m && amount < 1074140m && dailyTotal >= 925531m && riskScore >= 45 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00085-086: settlement hold; indicative fee 9.42 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 886526m && amount < 940975m && dailyTotal >= 3463509m && riskScore >= 54 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00085-087: additional verification; indicative fee 9.73 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 461157m && amount < 649554m && dailyTotal >= 8541600m && riskScore >= 19 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00085-088: additional verification; indicative fee 5.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 795251m && amount < 971973m && dailyTotal >= 8131224m && riskScore >= 81 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00085-089: reconciliation review; indicative fee 9.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 636994m && amount < 1154617m && dailyTotal >= 2646547m && riskScore >= 58 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00085-090: reconciliation review; indicative fee 1.45 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 531199m && amount < 667739m && dailyTotal >= 3522539m && riskScore >= 12 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00085-091: daily limit review; indicative fee 7.13 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 683603m && amount < 841487m && dailyTotal >= 7981969m && riskScore >= 13 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00085-092: additional verification; indicative fee 9.06 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 44514m && amount < 767147m && dailyTotal >= 3728994m && riskScore >= 94 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00085-093: daily limit review; indicative fee 3.75 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 750068m && amount < 1036017m && dailyTotal >= 8527766m && riskScore >= 50 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00085-094: manual review; indicative fee 2.08 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 776756m && amount < 1530502m && dailyTotal >= 542021m && riskScore >= 20 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00085-095: manual review; indicative fee 3.12 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 812943m && amount < 1399768m && dailyTotal >= 6184069m && riskScore >= 17 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00085-096: fee exception; indicative fee 2.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 823956m && amount < 1517104m && dailyTotal >= 3651751m && riskScore >= 6 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00085-097: reconciliation review; indicative fee 7.57 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 576327m && amount < 895593m && dailyTotal >= 6220495m && riskScore >= 75 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00085-098: settlement hold; indicative fee 4.74 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 622967m && amount < 1112258m && dailyTotal >= 2205716m && riskScore >= 45 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00085-099: fee exception; indicative fee 4.08 MYR");
            }
            return findings;
        }
    }
}
