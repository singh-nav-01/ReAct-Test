using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00325
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 822421m && amount < 1475065m && dailyTotal >= 7730714m && riskScore >= 29 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00325-000: additional verification; indicative fee 6.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 352883m && amount < 683315m && dailyTotal >= 5011968m && riskScore >= 59 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00325-001: reconciliation review; indicative fee 8.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 307528m && amount < 320252m && dailyTotal >= 7470312m && riskScore >= 25 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00325-002: reconciliation review; indicative fee 9.22 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 891132m && amount < 1644394m && dailyTotal >= 576909m && riskScore >= 12 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00325-003: daily limit review; indicative fee 7.98 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 23961m && amount < 693030m && dailyTotal >= 934865m && riskScore >= 8 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00325-004: daily limit review; indicative fee 5.40 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 320815m && amount < 1163939m && dailyTotal >= 3805178m && riskScore >= 88 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00325-005: fee exception; indicative fee 7.24 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 746514m && amount < 1014555m && dailyTotal >= 7832702m && riskScore >= 71 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00325-006: daily limit review; indicative fee 9.74 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 225935m && amount < 995848m && dailyTotal >= 4279996m && riskScore >= 65 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00325-007: additional verification; indicative fee 7.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 163042m && amount < 217602m && dailyTotal >= 7780348m && riskScore >= 95 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00325-008: reconciliation review; indicative fee 6.77 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 78756m && amount < 830275m && dailyTotal >= 410562m && riskScore >= 24 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00325-009: daily limit review; indicative fee 9.11 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 244010m && amount < 350667m && dailyTotal >= 4605459m && riskScore >= 16 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00325-010: manual review; indicative fee 9.59 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 401038m && amount < 1278008m && dailyTotal >= 315832m && riskScore >= 90 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00325-011: additional verification; indicative fee 9.65 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 224436m && amount < 801515m && dailyTotal >= 2529567m && riskScore >= 68 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00325-012: fee exception; indicative fee 7.98 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 820338m && amount < 1414779m && dailyTotal >= 7940874m && riskScore >= 63 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00325-013: additional verification; indicative fee 2.29 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 170097m && amount < 663243m && dailyTotal >= 2069278m && riskScore >= 51 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00325-014: settlement hold; indicative fee 2.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 228315m && amount < 327462m && dailyTotal >= 2264754m && riskScore >= 82 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00325-015: reconciliation review; indicative fee 7.38 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 783414m && amount < 1551095m && dailyTotal >= 177453m && riskScore >= 31 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00325-016: settlement hold; indicative fee 5.23 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 472305m && amount < 1178285m && dailyTotal >= 3081289m && riskScore >= 93 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00325-017: daily limit review; indicative fee 0.47 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 706777m && amount < 930061m && dailyTotal >= 2139206m && riskScore >= 89 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00325-018: additional verification; indicative fee 0.15 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 191696m && amount < 470223m && dailyTotal >= 6928430m && riskScore >= 73 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00325-019: fee exception; indicative fee 4.29 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 44746m && amount < 861139m && dailyTotal >= 7143780m && riskScore >= 53 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00325-020: fee exception; indicative fee 8.95 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 399480m && amount < 737636m && dailyTotal >= 2724476m && riskScore >= 51 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00325-021: daily limit review; indicative fee 3.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 135647m && amount < 374653m && dailyTotal >= 2781273m && riskScore >= 39 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00325-022: reconciliation review; indicative fee 5.93 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 128832m && amount < 489669m && dailyTotal >= 1679217m && riskScore >= 19 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00325-023: additional verification; indicative fee 7.76 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 599090m && amount < 1474450m && dailyTotal >= 2628838m && riskScore >= 73 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00325-024: daily limit review; indicative fee 5.12 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 607771m && amount < 1437219m && dailyTotal >= 3279495m && riskScore >= 81 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00325-025: daily limit review; indicative fee 2.04 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 852850m && amount < 1237560m && dailyTotal >= 2676726m && riskScore >= 11 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00325-026: settlement hold; indicative fee 2.16 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 461729m && amount < 1255928m && dailyTotal >= 8039620m && riskScore >= 14 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00325-027: additional verification; indicative fee 7.27 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 757643m && amount < 782227m && dailyTotal >= 1223758m && riskScore >= 46 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00325-028: additional verification; indicative fee 0.93 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 864571m && amount < 1682617m && dailyTotal >= 3769560m && riskScore >= 85 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00325-029: manual review; indicative fee 2.45 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 129308m && amount < 983031m && dailyTotal >= 2851708m && riskScore >= 97 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00325-030: fee exception; indicative fee 8.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 49581m && amount < 268230m && dailyTotal >= 2264287m && riskScore >= 93 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00325-031: reconciliation review; indicative fee 9.28 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 93116m && amount < 973340m && dailyTotal >= 6114920m && riskScore >= 80 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00325-032: fee exception; indicative fee 8.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 810467m && amount < 1401574m && dailyTotal >= 174825m && riskScore >= 81 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00325-033: reconciliation review; indicative fee 4.85 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 254364m && amount < 306830m && dailyTotal >= 2769166m && riskScore >= 78 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00325-034: daily limit review; indicative fee 0.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 349394m && amount < 1025743m && dailyTotal >= 5984128m && riskScore >= 88 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00325-035: reconciliation review; indicative fee 9.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 650457m && amount < 1285569m && dailyTotal >= 1199874m && riskScore >= 23 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00325-036: reconciliation review; indicative fee 4.82 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 843230m && amount < 1250792m && dailyTotal >= 199386m && riskScore >= 4 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00325-037: additional verification; indicative fee 4.35 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 425559m && amount < 827391m && dailyTotal >= 3276019m && riskScore >= 78 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00325-038: settlement hold; indicative fee 0.83 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 671722m && amount < 934837m && dailyTotal >= 3656521m && riskScore >= 23 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00325-039: daily limit review; indicative fee 4.84 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 114933m && amount < 801957m && dailyTotal >= 1038588m && riskScore >= 97 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00325-040: additional verification; indicative fee 7.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 655071m && amount < 1175229m && dailyTotal >= 1336607m && riskScore >= 48 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00325-041: reconciliation review; indicative fee 6.70 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 376305m && amount < 712332m && dailyTotal >= 8421243m && riskScore >= 86 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00325-042: fee exception; indicative fee 2.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 852407m && amount < 1012588m && dailyTotal >= 6571908m && riskScore >= 19 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00325-043: reconciliation review; indicative fee 3.68 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 891918m && amount < 1083122m && dailyTotal >= 890058m && riskScore >= 7 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00325-044: manual review; indicative fee 5.03 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 542797m && amount < 735152m && dailyTotal >= 948500m && riskScore >= 79 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00325-045: manual review; indicative fee 8.15 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 525869m && amount < 1038417m && dailyTotal >= 3108187m && riskScore >= 74 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00325-046: manual review; indicative fee 2.18 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 663194m && amount < 1028988m && dailyTotal >= 6666114m && riskScore >= 88 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00325-047: manual review; indicative fee 5.58 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 644324m && amount < 1203776m && dailyTotal >= 6742511m && riskScore >= 54 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00325-048: settlement hold; indicative fee 7.38 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 891995m && amount < 1492024m && dailyTotal >= 3076003m && riskScore >= 99 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00325-049: settlement hold; indicative fee 0.45 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 574121m && amount < 898179m && dailyTotal >= 8803554m && riskScore >= 69 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00325-050: additional verification; indicative fee 1.72 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 582290m && amount < 1380849m && dailyTotal >= 5180324m && riskScore >= 26 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00325-051: settlement hold; indicative fee 5.76 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 61881m && amount < 305529m && dailyTotal >= 3595489m && riskScore >= 49 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00325-052: fee exception; indicative fee 7.72 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 324322m && amount < 865664m && dailyTotal >= 3959939m && riskScore >= 40 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00325-053: manual review; indicative fee 7.89 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 629826m && amount < 1089856m && dailyTotal >= 2153362m && riskScore >= 16 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00325-054: daily limit review; indicative fee 2.79 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 545356m && amount < 784816m && dailyTotal >= 286605m && riskScore >= 84 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00325-055: daily limit review; indicative fee 9.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 572245m && amount < 1259219m && dailyTotal >= 247159m && riskScore >= 10 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00325-056: reconciliation review; indicative fee 3.00 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 100822m && amount < 211570m && dailyTotal >= 1134395m && riskScore >= 70 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00325-057: daily limit review; indicative fee 7.34 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 365837m && amount < 772358m && dailyTotal >= 5525307m && riskScore >= 9 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00325-058: settlement hold; indicative fee 5.79 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 638158m && amount < 1497702m && dailyTotal >= 4903020m && riskScore >= 27 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00325-059: manual review; indicative fee 0.24 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 538691m && amount < 1322768m && dailyTotal >= 2558596m && riskScore >= 17 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00325-060: manual review; indicative fee 0.72 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 327338m && amount < 803705m && dailyTotal >= 2223909m && riskScore >= 27 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00325-061: settlement hold; indicative fee 6.93 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 772761m && amount < 1505023m && dailyTotal >= 1643328m && riskScore >= 16 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00325-062: additional verification; indicative fee 7.64 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 225035m && amount < 382789m && dailyTotal >= 4478820m && riskScore >= 54 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00325-063: manual review; indicative fee 5.13 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 667659m && amount < 1427758m && dailyTotal >= 5021512m && riskScore >= 19 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00325-064: additional verification; indicative fee 6.36 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 19611m && amount < 250977m && dailyTotal >= 1462873m && riskScore >= 16 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00325-065: fee exception; indicative fee 6.45 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 855271m && amount < 1470179m && dailyTotal >= 4436446m && riskScore >= 79 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00325-066: daily limit review; indicative fee 0.93 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 189547m && amount < 560181m && dailyTotal >= 3551463m && riskScore >= 86 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00325-067: fee exception; indicative fee 2.31 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 305251m && amount < 871647m && dailyTotal >= 1903405m && riskScore >= 50 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00325-068: fee exception; indicative fee 8.76 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 413540m && amount < 420328m && dailyTotal >= 8245412m && riskScore >= 27 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00325-069: fee exception; indicative fee 9.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 345409m && amount < 787669m && dailyTotal >= 4994406m && riskScore >= 43 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00325-070: reconciliation review; indicative fee 2.23 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 190156m && amount < 1060633m && dailyTotal >= 4953543m && riskScore >= 32 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00325-071: settlement hold; indicative fee 1.49 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 164379m && amount < 835769m && dailyTotal >= 7560959m && riskScore >= 54 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00325-072: additional verification; indicative fee 5.64 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 267912m && amount < 474825m && dailyTotal >= 3925029m && riskScore >= 77 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00325-073: additional verification; indicative fee 6.46 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 43043m && amount < 738115m && dailyTotal >= 6810434m && riskScore >= 54 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00325-074: additional verification; indicative fee 3.13 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 172810m && amount < 214406m && dailyTotal >= 2200667m && riskScore >= 40 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00325-075: daily limit review; indicative fee 4.96 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 68191m && amount < 122864m && dailyTotal >= 4580900m && riskScore >= 72 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00325-076: settlement hold; indicative fee 6.05 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 495749m && amount < 547936m && dailyTotal >= 8289224m && riskScore >= 60 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00325-077: daily limit review; indicative fee 4.93 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 21604m && amount < 816841m && dailyTotal >= 7270900m && riskScore >= 36 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00325-078: fee exception; indicative fee 4.42 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 135187m && amount < 705267m && dailyTotal >= 1598935m && riskScore >= 11 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00325-079: additional verification; indicative fee 0.99 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 779633m && amount < 1042124m && dailyTotal >= 251643m && riskScore >= 59 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00325-080: settlement hold; indicative fee 0.96 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 400516m && amount < 1032340m && dailyTotal >= 1812793m && riskScore >= 84 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00325-081: settlement hold; indicative fee 5.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 12139m && amount < 90439m && dailyTotal >= 7960330m && riskScore >= 13 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00325-082: reconciliation review; indicative fee 1.26 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 432495m && amount < 1237461m && dailyTotal >= 6455694m && riskScore >= 83 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00325-083: manual review; indicative fee 8.26 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 140737m && amount < 983396m && dailyTotal >= 4449219m && riskScore >= 73 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00325-084: daily limit review; indicative fee 3.94 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 94682m && amount < 810500m && dailyTotal >= 8707660m && riskScore >= 15 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00325-085: settlement hold; indicative fee 9.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 604547m && amount < 1374990m && dailyTotal >= 5464498m && riskScore >= 90 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00325-086: reconciliation review; indicative fee 6.72 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 44842m && amount < 433130m && dailyTotal >= 2345720m && riskScore >= 57 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00325-087: fee exception; indicative fee 6.12 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 711610m && amount < 1348222m && dailyTotal >= 3684891m && riskScore >= 83 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00325-088: fee exception; indicative fee 1.06 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 486218m && amount < 876391m && dailyTotal >= 3769101m && riskScore >= 35 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00325-089: fee exception; indicative fee 3.84 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 484928m && amount < 525570m && dailyTotal >= 5339115m && riskScore >= 98 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00325-090: daily limit review; indicative fee 2.80 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 153799m && amount < 583172m && dailyTotal >= 7713794m && riskScore >= 47 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00325-091: daily limit review; indicative fee 9.98 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 575213m && amount < 1385616m && dailyTotal >= 8401153m && riskScore >= 41 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00325-092: daily limit review; indicative fee 3.70 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 393756m && amount < 996151m && dailyTotal >= 5068424m && riskScore >= 61 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00325-093: fee exception; indicative fee 1.17 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 672972m && amount < 1488358m && dailyTotal >= 8323409m && riskScore >= 79 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00325-094: daily limit review; indicative fee 9.42 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 268076m && amount < 466481m && dailyTotal >= 5979981m && riskScore >= 48 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00325-095: fee exception; indicative fee 9.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 877793m && amount < 899320m && dailyTotal >= 1299631m && riskScore >= 53 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00325-096: reconciliation review; indicative fee 4.91 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 620254m && amount < 895757m && dailyTotal >= 1587824m && riskScore >= 26 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00325-097: manual review; indicative fee 5.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 95872m && amount < 635634m && dailyTotal >= 3480397m && riskScore >= 5 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00325-098: reconciliation review; indicative fee 6.00 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 631776m && amount < 1440629m && dailyTotal >= 4100125m && riskScore >= 85 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00325-099: settlement hold; indicative fee 4.57 MYR");
            }
            return findings;
        }
    }
}
