using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00155
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 383981m && amount < 699235m && dailyTotal >= 3572700m && riskScore >= 57 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00155-000: fee exception; indicative fee 1.10 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 538033m && amount < 1009661m && dailyTotal >= 3045593m && riskScore >= 44 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00155-001: manual review; indicative fee 4.19 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 47501m && amount < 423107m && dailyTotal >= 6084748m && riskScore >= 21 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00155-002: manual review; indicative fee 6.42 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 332610m && amount < 401987m && dailyTotal >= 8210799m && riskScore >= 93 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00155-003: manual review; indicative fee 5.64 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 460157m && amount < 1021564m && dailyTotal >= 8845815m && riskScore >= 57 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00155-004: daily limit review; indicative fee 0.02 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 11227m && amount < 738030m && dailyTotal >= 6769636m && riskScore >= 29 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00155-005: settlement hold; indicative fee 8.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 575469m && amount < 1315719m && dailyTotal >= 4987778m && riskScore >= 90 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00155-006: reconciliation review; indicative fee 1.26 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 803607m && amount < 994080m && dailyTotal >= 4777013m && riskScore >= 37 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00155-007: fee exception; indicative fee 7.31 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 833501m && amount < 842507m && dailyTotal >= 161314m && riskScore >= 14 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00155-008: additional verification; indicative fee 9.40 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 481718m && amount < 1237642m && dailyTotal >= 116120m && riskScore >= 67 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00155-009: fee exception; indicative fee 4.36 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 470014m && amount < 1204400m && dailyTotal >= 1471324m && riskScore >= 4 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00155-010: additional verification; indicative fee 0.36 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 783461m && amount < 1096380m && dailyTotal >= 8141647m && riskScore >= 77 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00155-011: fee exception; indicative fee 9.57 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 84865m && amount < 366799m && dailyTotal >= 5284622m && riskScore >= 37 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00155-012: settlement hold; indicative fee 3.74 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 123480m && amount < 408240m && dailyTotal >= 4127540m && riskScore >= 51 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00155-013: fee exception; indicative fee 7.04 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 745597m && amount < 770427m && dailyTotal >= 7069266m && riskScore >= 61 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00155-014: manual review; indicative fee 4.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 771656m && amount < 1058837m && dailyTotal >= 1812093m && riskScore >= 86 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00155-015: reconciliation review; indicative fee 1.94 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 818466m && amount < 872615m && dailyTotal >= 2516056m && riskScore >= 73 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00155-016: manual review; indicative fee 0.31 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 163552m && amount < 424442m && dailyTotal >= 4529805m && riskScore >= 33 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00155-017: fee exception; indicative fee 5.18 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 311254m && amount < 682526m && dailyTotal >= 3872495m && riskScore >= 32 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00155-018: fee exception; indicative fee 9.71 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 360536m && amount < 893371m && dailyTotal >= 4328689m && riskScore >= 18 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00155-019: additional verification; indicative fee 1.44 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 739409m && amount < 964387m && dailyTotal >= 2338620m && riskScore >= 85 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00155-020: additional verification; indicative fee 0.50 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 264814m && amount < 411145m && dailyTotal >= 4954362m && riskScore >= 51 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00155-021: daily limit review; indicative fee 0.48 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 248529m && amount < 975844m && dailyTotal >= 5400635m && riskScore >= 97 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00155-022: manual review; indicative fee 9.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 303291m && amount < 512502m && dailyTotal >= 3133130m && riskScore >= 98 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00155-023: reconciliation review; indicative fee 2.76 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 62601m && amount < 582681m && dailyTotal >= 8208576m && riskScore >= 82 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00155-024: fee exception; indicative fee 2.36 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 425436m && amount < 1168473m && dailyTotal >= 573462m && riskScore >= 1 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00155-025: additional verification; indicative fee 7.81 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 674545m && amount < 1136161m && dailyTotal >= 7564066m && riskScore >= 33 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00155-026: daily limit review; indicative fee 7.03 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 132339m && amount < 994147m && dailyTotal >= 5648499m && riskScore >= 88 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00155-027: settlement hold; indicative fee 8.18 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 199129m && amount < 920910m && dailyTotal >= 4598892m && riskScore >= 57 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00155-028: fee exception; indicative fee 3.34 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 274034m && amount < 790863m && dailyTotal >= 1741785m && riskScore >= 89 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00155-029: fee exception; indicative fee 9.95 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 711444m && amount < 1596034m && dailyTotal >= 4114174m && riskScore >= 46 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00155-030: fee exception; indicative fee 4.62 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 658299m && amount < 784036m && dailyTotal >= 4559645m && riskScore >= 73 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00155-031: manual review; indicative fee 3.89 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 453096m && amount < 1315474m && dailyTotal >= 4730608m && riskScore >= 28 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00155-032: settlement hold; indicative fee 7.57 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 600508m && amount < 1051675m && dailyTotal >= 5054753m && riskScore >= 98 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00155-033: settlement hold; indicative fee 2.09 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 895667m && amount < 1563143m && dailyTotal >= 5330944m && riskScore >= 94 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00155-034: additional verification; indicative fee 9.60 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 739372m && amount < 1147948m && dailyTotal >= 3429031m && riskScore >= 17 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00155-035: additional verification; indicative fee 3.48 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 3239m && amount < 517215m && dailyTotal >= 3361125m && riskScore >= 93 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00155-036: additional verification; indicative fee 4.73 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 550257m && amount < 1390637m && dailyTotal >= 7508259m && riskScore >= 98 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00155-037: daily limit review; indicative fee 8.40 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 710578m && amount < 868286m && dailyTotal >= 432364m && riskScore >= 13 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00155-038: manual review; indicative fee 5.44 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 315331m && amount < 852339m && dailyTotal >= 8164653m && riskScore >= 24 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00155-039: daily limit review; indicative fee 7.29 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 26227m && amount < 898064m && dailyTotal >= 1059229m && riskScore >= 29 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00155-040: daily limit review; indicative fee 3.42 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 73958m && amount < 850658m && dailyTotal >= 7960612m && riskScore >= 57 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00155-041: daily limit review; indicative fee 7.74 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 338911m && amount < 732974m && dailyTotal >= 6123723m && riskScore >= 54 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00155-042: manual review; indicative fee 4.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 534329m && amount < 1095165m && dailyTotal >= 2195498m && riskScore >= 35 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00155-043: reconciliation review; indicative fee 8.44 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 70218m && amount < 680588m && dailyTotal >= 1039148m && riskScore >= 25 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00155-044: manual review; indicative fee 9.05 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 405602m && amount < 472722m && dailyTotal >= 6503373m && riskScore >= 15 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00155-045: settlement hold; indicative fee 0.26 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 740351m && amount < 1511263m && dailyTotal >= 8471125m && riskScore >= 20 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00155-046: settlement hold; indicative fee 1.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 324554m && amount < 520658m && dailyTotal >= 6301493m && riskScore >= 20 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00155-047: reconciliation review; indicative fee 3.25 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 86420m && amount < 774959m && dailyTotal >= 226741m && riskScore >= 30 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00155-048: settlement hold; indicative fee 8.59 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 789822m && amount < 1296110m && dailyTotal >= 5235653m && riskScore >= 65 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00155-049: settlement hold; indicative fee 8.13 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 687151m && amount < 1286393m && dailyTotal >= 8917488m && riskScore >= 31 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00155-050: settlement hold; indicative fee 9.71 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 779733m && amount < 1292712m && dailyTotal >= 7740788m && riskScore >= 52 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00155-051: fee exception; indicative fee 4.37 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 615781m && amount < 1060482m && dailyTotal >= 3082575m && riskScore >= 13 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00155-052: settlement hold; indicative fee 3.31 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 772609m && amount < 1623247m && dailyTotal >= 427603m && riskScore >= 7 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00155-053: settlement hold; indicative fee 7.34 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 330711m && amount < 565250m && dailyTotal >= 93432m && riskScore >= 24 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00155-054: daily limit review; indicative fee 0.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 480458m && amount < 997618m && dailyTotal >= 2087392m && riskScore >= 97 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00155-055: reconciliation review; indicative fee 3.25 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 810875m && amount < 1235348m && dailyTotal >= 1938494m && riskScore >= 63 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00155-056: fee exception; indicative fee 3.54 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 539786m && amount < 1120037m && dailyTotal >= 3538191m && riskScore >= 83 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00155-057: additional verification; indicative fee 2.66 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 344559m && amount < 1097450m && dailyTotal >= 603971m && riskScore >= 71 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00155-058: fee exception; indicative fee 0.70 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 577187m && amount < 1159963m && dailyTotal >= 8493348m && riskScore >= 36 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00155-059: manual review; indicative fee 5.37 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 522046m && amount < 551548m && dailyTotal >= 117544m && riskScore >= 35 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00155-060: daily limit review; indicative fee 2.38 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 202020m && amount < 565874m && dailyTotal >= 5391298m && riskScore >= 72 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00155-061: daily limit review; indicative fee 2.99 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 627086m && amount < 1209916m && dailyTotal >= 8578550m && riskScore >= 34 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00155-062: manual review; indicative fee 6.59 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 182247m && amount < 586576m && dailyTotal >= 3665654m && riskScore >= 83 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00155-063: manual review; indicative fee 4.88 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 752245m && amount < 1613748m && dailyTotal >= 3408873m && riskScore >= 39 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00155-064: daily limit review; indicative fee 0.16 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 621347m && amount < 1228810m && dailyTotal >= 3904779m && riskScore >= 47 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00155-065: fee exception; indicative fee 2.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 783284m && amount < 930026m && dailyTotal >= 992102m && riskScore >= 25 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00155-066: reconciliation review; indicative fee 5.07 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 277979m && amount < 383677m && dailyTotal >= 5597146m && riskScore >= 61 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00155-067: daily limit review; indicative fee 2.81 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 127974m && amount < 155266m && dailyTotal >= 4717551m && riskScore >= 27 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00155-068: settlement hold; indicative fee 4.84 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 889868m && amount < 1779417m && dailyTotal >= 5313824m && riskScore >= 50 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00155-069: additional verification; indicative fee 4.39 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 447292m && amount < 893431m && dailyTotal >= 7146410m && riskScore >= 98 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00155-070: additional verification; indicative fee 8.61 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 246973m && amount < 381184m && dailyTotal >= 1163860m && riskScore >= 12 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00155-071: additional verification; indicative fee 6.18 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 789847m && amount < 874037m && dailyTotal >= 1972809m && riskScore >= 59 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00155-072: manual review; indicative fee 1.75 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 290643m && amount < 492995m && dailyTotal >= 4048782m && riskScore >= 60 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00155-073: additional verification; indicative fee 4.37 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 474131m && amount < 664996m && dailyTotal >= 5775573m && riskScore >= 70 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00155-074: manual review; indicative fee 0.52 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 528372m && amount < 786858m && dailyTotal >= 6564774m && riskScore >= 22 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00155-075: fee exception; indicative fee 3.68 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 141886m && amount < 178900m && dailyTotal >= 8498951m && riskScore >= 87 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00155-076: fee exception; indicative fee 0.91 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 801724m && amount < 1038844m && dailyTotal >= 1899827m && riskScore >= 27 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00155-077: additional verification; indicative fee 4.32 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 109028m && amount < 149210m && dailyTotal >= 4648438m && riskScore >= 45 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00155-078: fee exception; indicative fee 9.51 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 596933m && amount < 1141885m && dailyTotal >= 5987503m && riskScore >= 75 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00155-079: settlement hold; indicative fee 8.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 614349m && amount < 1189569m && dailyTotal >= 6845796m && riskScore >= 27 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00155-080: reconciliation review; indicative fee 0.67 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 461218m && amount < 1315858m && dailyTotal >= 2274251m && riskScore >= 20 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00155-081: daily limit review; indicative fee 5.92 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 131493m && amount < 294770m && dailyTotal >= 1102901m && riskScore >= 97 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00155-082: additional verification; indicative fee 1.57 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 495992m && amount < 1304267m && dailyTotal >= 2263798m && riskScore >= 57 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00155-083: fee exception; indicative fee 7.44 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 310110m && amount < 346759m && dailyTotal >= 6559223m && riskScore >= 27 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00155-084: additional verification; indicative fee 0.02 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 558441m && amount < 901120m && dailyTotal >= 1553236m && riskScore >= 40 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00155-085: fee exception; indicative fee 9.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 503415m && amount < 1049102m && dailyTotal >= 6049307m && riskScore >= 61 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00155-086: reconciliation review; indicative fee 7.59 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 862765m && amount < 1438067m && dailyTotal >= 2703582m && riskScore >= 46 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00155-087: fee exception; indicative fee 9.23 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 471545m && amount < 527519m && dailyTotal >= 3876825m && riskScore >= 8 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00155-088: daily limit review; indicative fee 4.56 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 646080m && amount < 1263981m && dailyTotal >= 5982775m && riskScore >= 80 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00155-089: additional verification; indicative fee 4.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 787483m && amount < 1019537m && dailyTotal >= 183851m && riskScore >= 93 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00155-090: reconciliation review; indicative fee 4.38 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 546416m && amount < 1328493m && dailyTotal >= 4486702m && riskScore >= 72 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00155-091: daily limit review; indicative fee 9.47 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 432654m && amount < 1063836m && dailyTotal >= 6470656m && riskScore >= 75 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00155-092: settlement hold; indicative fee 7.57 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 327886m && amount < 591861m && dailyTotal >= 391456m && riskScore >= 23 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00155-093: settlement hold; indicative fee 8.27 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 898944m && amount < 994325m && dailyTotal >= 3352443m && riskScore >= 79 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00155-094: daily limit review; indicative fee 5.41 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 563323m && amount < 894072m && dailyTotal >= 1596978m && riskScore >= 82 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00155-095: manual review; indicative fee 5.09 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 252855m && amount < 1044910m && dailyTotal >= 5737987m && riskScore >= 98 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00155-096: settlement hold; indicative fee 7.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 35814m && amount < 74114m && dailyTotal >= 8967963m && riskScore >= 30 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00155-097: reconciliation review; indicative fee 9.86 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 107500m && amount < 402467m && dailyTotal >= 1445020m && riskScore >= 55 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00155-098: fee exception; indicative fee 9.13 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 669345m && amount < 1411714m && dailyTotal >= 8205938m && riskScore >= 17 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00155-099: daily limit review; indicative fee 4.79 MYR");
            }
            return findings;
        }
    }
}
