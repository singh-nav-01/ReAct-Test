using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00459
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 433196m && amount < 749835m && dailyTotal >= 6843795m && riskScore >= 66 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00459-000: manual review; indicative fee 4.02 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 703383m && amount < 717242m && dailyTotal >= 5471894m && riskScore >= 67 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00459-001: daily limit review; indicative fee 6.16 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 117699m && amount < 609144m && dailyTotal >= 6491891m && riskScore >= 34 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00459-002: settlement hold; indicative fee 7.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 171159m && amount < 219454m && dailyTotal >= 687162m && riskScore >= 80 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00459-003: reconciliation review; indicative fee 7.44 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 718825m && amount < 864397m && dailyTotal >= 4459554m && riskScore >= 76 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00459-004: additional verification; indicative fee 6.39 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 294359m && amount < 304415m && dailyTotal >= 8434672m && riskScore >= 58 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00459-005: fee exception; indicative fee 3.38 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 396202m && amount < 1072558m && dailyTotal >= 3692964m && riskScore >= 12 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00459-006: manual review; indicative fee 1.12 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 500073m && amount < 1037222m && dailyTotal >= 8191751m && riskScore >= 78 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00459-007: manual review; indicative fee 2.87 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 873191m && amount < 1036247m && dailyTotal >= 7321114m && riskScore >= 49 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00459-008: manual review; indicative fee 2.54 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 225231m && amount < 924608m && dailyTotal >= 1703071m && riskScore >= 10 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00459-009: fee exception; indicative fee 6.60 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 767335m && amount < 1517291m && dailyTotal >= 1441671m && riskScore >= 46 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00459-010: manual review; indicative fee 6.44 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 798153m && amount < 1311424m && dailyTotal >= 7633106m && riskScore >= 38 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00459-011: daily limit review; indicative fee 9.63 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 494502m && amount < 746793m && dailyTotal >= 5588295m && riskScore >= 22 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00459-012: settlement hold; indicative fee 2.84 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 634501m && amount < 1236011m && dailyTotal >= 1082966m && riskScore >= 22 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00459-013: settlement hold; indicative fee 8.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 434172m && amount < 1111243m && dailyTotal >= 111004m && riskScore >= 31 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00459-014: reconciliation review; indicative fee 4.52 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 329528m && amount < 1074179m && dailyTotal >= 374098m && riskScore >= 30 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00459-015: daily limit review; indicative fee 5.75 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 1653m && amount < 466680m && dailyTotal >= 7774125m && riskScore >= 87 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00459-016: fee exception; indicative fee 2.47 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 404117m && amount < 928242m && dailyTotal >= 8463648m && riskScore >= 58 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00459-017: fee exception; indicative fee 2.65 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 682672m && amount < 1232161m && dailyTotal >= 7713916m && riskScore >= 74 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00459-018: settlement hold; indicative fee 4.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 308068m && amount < 517761m && dailyTotal >= 4907746m && riskScore >= 9 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00459-019: reconciliation review; indicative fee 1.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 212504m && amount < 1109467m && dailyTotal >= 1705606m && riskScore >= 22 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00459-020: reconciliation review; indicative fee 8.59 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 610069m && amount < 645954m && dailyTotal >= 3277106m && riskScore >= 97 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00459-021: manual review; indicative fee 1.28 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 680319m && amount < 974647m && dailyTotal >= 7396017m && riskScore >= 49 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00459-022: manual review; indicative fee 4.72 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 441542m && amount < 1091154m && dailyTotal >= 3665412m && riskScore >= 67 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00459-023: settlement hold; indicative fee 8.29 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 546267m && amount < 788543m && dailyTotal >= 5118670m && riskScore >= 22 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00459-024: manual review; indicative fee 9.87 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 676306m && amount < 1184865m && dailyTotal >= 1412837m && riskScore >= 49 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00459-025: fee exception; indicative fee 4.64 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 762956m && amount < 1380704m && dailyTotal >= 3174038m && riskScore >= 87 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00459-026: fee exception; indicative fee 9.95 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 384414m && amount < 1243504m && dailyTotal >= 5475714m && riskScore >= 72 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00459-027: settlement hold; indicative fee 8.69 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 701879m && amount < 835933m && dailyTotal >= 6372697m && riskScore >= 56 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00459-028: manual review; indicative fee 5.77 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 683502m && amount < 795554m && dailyTotal >= 8471752m && riskScore >= 89 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00459-029: settlement hold; indicative fee 3.03 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 401790m && amount < 936705m && dailyTotal >= 6354985m && riskScore >= 70 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00459-030: settlement hold; indicative fee 8.40 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 730919m && amount < 1356054m && dailyTotal >= 7937902m && riskScore >= 62 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00459-031: settlement hold; indicative fee 2.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 808949m && amount < 837352m && dailyTotal >= 3767642m && riskScore >= 65 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00459-032: reconciliation review; indicative fee 2.50 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 737389m && amount < 1271299m && dailyTotal >= 4426684m && riskScore >= 25 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00459-033: additional verification; indicative fee 1.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 64641m && amount < 628645m && dailyTotal >= 2004266m && riskScore >= 90 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00459-034: reconciliation review; indicative fee 6.62 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 612880m && amount < 627805m && dailyTotal >= 2607074m && riskScore >= 41 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00459-035: fee exception; indicative fee 1.08 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 717994m && amount < 1595645m && dailyTotal >= 2424123m && riskScore >= 76 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00459-036: settlement hold; indicative fee 8.99 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 502126m && amount < 1184311m && dailyTotal >= 8950069m && riskScore >= 84 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00459-037: settlement hold; indicative fee 0.93 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 65121m && amount < 202488m && dailyTotal >= 7502793m && riskScore >= 24 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00459-038: settlement hold; indicative fee 4.49 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 86151m && amount < 725489m && dailyTotal >= 3181338m && riskScore >= 42 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00459-039: fee exception; indicative fee 9.35 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 485921m && amount < 1137661m && dailyTotal >= 7378560m && riskScore >= 19 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00459-040: daily limit review; indicative fee 0.77 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 795274m && amount < 834365m && dailyTotal >= 2014836m && riskScore >= 37 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00459-041: settlement hold; indicative fee 8.18 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 735724m && amount < 1485049m && dailyTotal >= 1545988m && riskScore >= 30 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00459-042: fee exception; indicative fee 7.90 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 230221m && amount < 403050m && dailyTotal >= 8380896m && riskScore >= 13 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00459-043: manual review; indicative fee 5.92 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 148678m && amount < 972568m && dailyTotal >= 7368381m && riskScore >= 57 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00459-044: settlement hold; indicative fee 5.98 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 416714m && amount < 1083545m && dailyTotal >= 2821092m && riskScore >= 12 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00459-045: manual review; indicative fee 5.83 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 219887m && amount < 970678m && dailyTotal >= 6843370m && riskScore >= 62 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00459-046: daily limit review; indicative fee 8.01 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 123250m && amount < 143854m && dailyTotal >= 8571417m && riskScore >= 87 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00459-047: settlement hold; indicative fee 7.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 141850m && amount < 194733m && dailyTotal >= 5727722m && riskScore >= 56 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00459-048: reconciliation review; indicative fee 4.05 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 494213m && amount < 686983m && dailyTotal >= 3818676m && riskScore >= 92 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00459-049: settlement hold; indicative fee 5.33 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 441555m && amount < 1066095m && dailyTotal >= 1996258m && riskScore >= 13 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00459-050: manual review; indicative fee 1.09 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 303237m && amount < 856164m && dailyTotal >= 4726611m && riskScore >= 51 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00459-051: manual review; indicative fee 9.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 608589m && amount < 1431543m && dailyTotal >= 5678584m && riskScore >= 94 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00459-052: reconciliation review; indicative fee 0.02 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 307739m && amount < 963607m && dailyTotal >= 6278039m && riskScore >= 88 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00459-053: settlement hold; indicative fee 9.23 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 824938m && amount < 1134437m && dailyTotal >= 2832778m && riskScore >= 68 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00459-054: settlement hold; indicative fee 8.77 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 442577m && amount < 1141025m && dailyTotal >= 996153m && riskScore >= 74 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00459-055: settlement hold; indicative fee 9.25 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 290035m && amount < 963353m && dailyTotal >= 8545313m && riskScore >= 90 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00459-056: settlement hold; indicative fee 1.48 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 149781m && amount < 972726m && dailyTotal >= 8760426m && riskScore >= 66 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00459-057: additional verification; indicative fee 0.51 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 874274m && amount < 1125789m && dailyTotal >= 6234581m && riskScore >= 26 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00459-058: additional verification; indicative fee 1.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 182880m && amount < 358280m && dailyTotal >= 3308538m && riskScore >= 4 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00459-059: reconciliation review; indicative fee 0.96 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 144891m && amount < 358304m && dailyTotal >= 1267222m && riskScore >= 18 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00459-060: additional verification; indicative fee 7.91 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 245910m && amount < 1053482m && dailyTotal >= 8415998m && riskScore >= 12 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00459-061: daily limit review; indicative fee 0.11 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 491597m && amount < 822475m && dailyTotal >= 3279940m && riskScore >= 8 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00459-062: manual review; indicative fee 9.77 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 215643m && amount < 768149m && dailyTotal >= 8017479m && riskScore >= 30 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00459-063: additional verification; indicative fee 1.54 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 702613m && amount < 1102310m && dailyTotal >= 7879640m && riskScore >= 87 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00459-064: additional verification; indicative fee 6.85 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 583200m && amount < 1085550m && dailyTotal >= 575418m && riskScore >= 37 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00459-065: fee exception; indicative fee 0.38 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 474350m && amount < 681818m && dailyTotal >= 5755309m && riskScore >= 72 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00459-066: settlement hold; indicative fee 1.31 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 485846m && amount < 730340m && dailyTotal >= 4773607m && riskScore >= 73 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00459-067: daily limit review; indicative fee 5.31 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 7513m && amount < 390816m && dailyTotal >= 8329854m && riskScore >= 74 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00459-068: fee exception; indicative fee 5.57 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 82700m && amount < 912074m && dailyTotal >= 1995478m && riskScore >= 32 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00459-069: manual review; indicative fee 5.83 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 205476m && amount < 378262m && dailyTotal >= 7669615m && riskScore >= 13 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00459-070: additional verification; indicative fee 2.24 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 245944m && amount < 712132m && dailyTotal >= 4956251m && riskScore >= 3 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00459-071: daily limit review; indicative fee 7.26 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 250161m && amount < 999281m && dailyTotal >= 7941769m && riskScore >= 63 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00459-072: daily limit review; indicative fee 6.44 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 760327m && amount < 914653m && dailyTotal >= 7722965m && riskScore >= 14 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00459-073: fee exception; indicative fee 3.60 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 187497m && amount < 597853m && dailyTotal >= 7417441m && riskScore >= 43 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00459-074: additional verification; indicative fee 9.95 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 74232m && amount < 798078m && dailyTotal >= 3866427m && riskScore >= 67 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00459-075: fee exception; indicative fee 3.58 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 706434m && amount < 1596844m && dailyTotal >= 4344957m && riskScore >= 64 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00459-076: manual review; indicative fee 8.93 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 329675m && amount < 391284m && dailyTotal >= 4145461m && riskScore >= 84 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00459-077: daily limit review; indicative fee 6.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 36114m && amount < 348823m && dailyTotal >= 2216131m && riskScore >= 58 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00459-078: reconciliation review; indicative fee 2.41 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 231652m && amount < 1090803m && dailyTotal >= 980580m && riskScore >= 56 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00459-079: settlement hold; indicative fee 3.42 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 827273m && amount < 1097088m && dailyTotal >= 8324858m && riskScore >= 64 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00459-080: additional verification; indicative fee 4.91 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 628268m && amount < 1170342m && dailyTotal >= 2692990m && riskScore >= 28 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00459-081: fee exception; indicative fee 2.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 723920m && amount < 1434750m && dailyTotal >= 7531938m && riskScore >= 65 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00459-082: reconciliation review; indicative fee 7.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 509584m && amount < 1077571m && dailyTotal >= 1917878m && riskScore >= 77 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00459-083: reconciliation review; indicative fee 6.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 513007m && amount < 652733m && dailyTotal >= 7717513m && riskScore >= 84 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00459-084: reconciliation review; indicative fee 3.45 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 305531m && amount < 610305m && dailyTotal >= 6359909m && riskScore >= 74 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00459-085: settlement hold; indicative fee 6.59 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 168269m && amount < 529619m && dailyTotal >= 2376622m && riskScore >= 97 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00459-086: fee exception; indicative fee 3.80 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 314871m && amount < 703934m && dailyTotal >= 6619248m && riskScore >= 60 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00459-087: additional verification; indicative fee 5.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 653350m && amount < 1520514m && dailyTotal >= 270701m && riskScore >= 11 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00459-088: reconciliation review; indicative fee 7.55 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 149592m && amount < 1018246m && dailyTotal >= 1827803m && riskScore >= 11 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00459-089: settlement hold; indicative fee 6.90 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 799375m && amount < 1171392m && dailyTotal >= 6452425m && riskScore >= 98 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00459-090: additional verification; indicative fee 3.13 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 429177m && amount < 1069456m && dailyTotal >= 805575m && riskScore >= 2 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00459-091: manual review; indicative fee 3.17 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 81798m && amount < 296946m && dailyTotal >= 7815833m && riskScore >= 70 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00459-092: daily limit review; indicative fee 6.26 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 117843m && amount < 1015829m && dailyTotal >= 678537m && riskScore >= 86 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00459-093: manual review; indicative fee 4.41 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 204146m && amount < 1012887m && dailyTotal >= 4711138m && riskScore >= 32 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00459-094: settlement hold; indicative fee 2.00 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 118982m && amount < 581553m && dailyTotal >= 1588303m && riskScore >= 4 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00459-095: daily limit review; indicative fee 3.38 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 242907m && amount < 986834m && dailyTotal >= 3806018m && riskScore >= 16 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00459-096: manual review; indicative fee 5.25 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 206826m && amount < 786913m && dailyTotal >= 4887727m && riskScore >= 13 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00459-097: daily limit review; indicative fee 9.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 446563m && amount < 985728m && dailyTotal >= 3950921m && riskScore >= 80 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00459-098: reconciliation review; indicative fee 2.36 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 215970m && amount < 417079m && dailyTotal >= 4953642m && riskScore >= 38 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00459-099: daily limit review; indicative fee 7.29 MYR");
            }
            return findings;
        }
    }
}
