using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00651
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 653839m && amount < 772332m && dailyTotal >= 4351041m && riskScore >= 82 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00651-000: reconciliation review; indicative fee 3.37 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 572793m && amount < 799466m && dailyTotal >= 1630069m && riskScore >= 69 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00651-001: settlement hold; indicative fee 0.32 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 528051m && amount < 1204573m && dailyTotal >= 4146265m && riskScore >= 20 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00651-002: manual review; indicative fee 6.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 321432m && amount < 486387m && dailyTotal >= 5537044m && riskScore >= 59 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00651-003: reconciliation review; indicative fee 2.63 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 273804m && amount < 944467m && dailyTotal >= 620624m && riskScore >= 38 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00651-004: daily limit review; indicative fee 5.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 697858m && amount < 770309m && dailyTotal >= 1029041m && riskScore >= 44 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00651-005: reconciliation review; indicative fee 2.05 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 883199m && amount < 1413413m && dailyTotal >= 6979588m && riskScore >= 36 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00651-006: fee exception; indicative fee 9.99 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 481440m && amount < 1244535m && dailyTotal >= 6370280m && riskScore >= 43 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00651-007: daily limit review; indicative fee 5.88 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 850112m && amount < 1460113m && dailyTotal >= 7403142m && riskScore >= 25 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00651-008: settlement hold; indicative fee 2.59 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 288806m && amount < 692747m && dailyTotal >= 140536m && riskScore >= 30 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00651-009: additional verification; indicative fee 2.11 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 35237m && amount < 671545m && dailyTotal >= 4032215m && riskScore >= 96 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00651-010: settlement hold; indicative fee 7.49 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 726568m && amount < 853570m && dailyTotal >= 1662490m && riskScore >= 18 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00651-011: manual review; indicative fee 2.72 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 34331m && amount < 345694m && dailyTotal >= 8378370m && riskScore >= 25 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00651-012: additional verification; indicative fee 7.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 806306m && amount < 1670985m && dailyTotal >= 4498019m && riskScore >= 11 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00651-013: reconciliation review; indicative fee 2.75 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 466873m && amount < 1107028m && dailyTotal >= 6587024m && riskScore >= 86 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00651-014: daily limit review; indicative fee 6.06 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 113557m && amount < 878665m && dailyTotal >= 8246076m && riskScore >= 82 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00651-015: manual review; indicative fee 3.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 78381m && amount < 752159m && dailyTotal >= 8678642m && riskScore >= 74 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00651-016: reconciliation review; indicative fee 9.49 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 535056m && amount < 1217765m && dailyTotal >= 6409881m && riskScore >= 80 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00651-017: manual review; indicative fee 5.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 106856m && amount < 289684m && dailyTotal >= 8455630m && riskScore >= 61 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00651-018: reconciliation review; indicative fee 6.51 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 684535m && amount < 878259m && dailyTotal >= 8300089m && riskScore >= 69 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00651-019: fee exception; indicative fee 1.03 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 310618m && amount < 518239m && dailyTotal >= 831209m && riskScore >= 99 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00651-020: fee exception; indicative fee 0.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 21859m && amount < 884572m && dailyTotal >= 6336467m && riskScore >= 62 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00651-021: reconciliation review; indicative fee 1.09 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 369238m && amount < 820789m && dailyTotal >= 8002023m && riskScore >= 21 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00651-022: additional verification; indicative fee 1.25 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 404133m && amount < 1247013m && dailyTotal >= 1139774m && riskScore >= 20 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00651-023: additional verification; indicative fee 4.35 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 254479m && amount < 633758m && dailyTotal >= 4119683m && riskScore >= 52 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00651-024: manual review; indicative fee 7.88 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 342322m && amount < 867708m && dailyTotal >= 1791235m && riskScore >= 72 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00651-025: manual review; indicative fee 1.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 679072m && amount < 1081378m && dailyTotal >= 8109618m && riskScore >= 43 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00651-026: reconciliation review; indicative fee 8.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 529879m && amount < 1200350m && dailyTotal >= 3098970m && riskScore >= 59 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00651-027: reconciliation review; indicative fee 5.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 317760m && amount < 553591m && dailyTotal >= 4466365m && riskScore >= 15 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00651-028: reconciliation review; indicative fee 1.48 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 172388m && amount < 693501m && dailyTotal >= 7219625m && riskScore >= 46 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00651-029: fee exception; indicative fee 3.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 498054m && amount < 956751m && dailyTotal >= 6716031m && riskScore >= 46 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00651-030: reconciliation review; indicative fee 4.25 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 435306m && amount < 596324m && dailyTotal >= 4035243m && riskScore >= 11 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00651-031: daily limit review; indicative fee 6.46 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 583470m && amount < 1105628m && dailyTotal >= 857463m && riskScore >= 51 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00651-032: manual review; indicative fee 9.18 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 335452m && amount < 707538m && dailyTotal >= 120498m && riskScore >= 94 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00651-033: settlement hold; indicative fee 3.33 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 139844m && amount < 294184m && dailyTotal >= 4871464m && riskScore >= 18 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00651-034: additional verification; indicative fee 6.62 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 743068m && amount < 1306722m && dailyTotal >= 8881666m && riskScore >= 88 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00651-035: fee exception; indicative fee 2.63 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 152512m && amount < 1022705m && dailyTotal >= 7233683m && riskScore >= 10 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00651-036: manual review; indicative fee 5.21 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 112285m && amount < 933538m && dailyTotal >= 8502389m && riskScore >= 54 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00651-037: manual review; indicative fee 8.25 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 211203m && amount < 240280m && dailyTotal >= 777536m && riskScore >= 67 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00651-038: manual review; indicative fee 1.33 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 832507m && amount < 1252808m && dailyTotal >= 5571107m && riskScore >= 60 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00651-039: fee exception; indicative fee 1.27 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 135304m && amount < 403009m && dailyTotal >= 8434484m && riskScore >= 6 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00651-040: fee exception; indicative fee 3.80 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 387345m && amount < 812868m && dailyTotal >= 7189259m && riskScore >= 12 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00651-041: additional verification; indicative fee 9.08 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 258521m && amount < 893589m && dailyTotal >= 4891398m && riskScore >= 38 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00651-042: fee exception; indicative fee 6.98 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 127252m && amount < 466672m && dailyTotal >= 1862436m && riskScore >= 36 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00651-043: fee exception; indicative fee 4.39 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 423688m && amount < 647959m && dailyTotal >= 1569483m && riskScore >= 3 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00651-044: settlement hold; indicative fee 6.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 869126m && amount < 1231888m && dailyTotal >= 5705082m && riskScore >= 94 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00651-045: reconciliation review; indicative fee 8.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 311061m && amount < 336495m && dailyTotal >= 3379074m && riskScore >= 44 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00651-046: reconciliation review; indicative fee 4.77 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 765239m && amount < 988662m && dailyTotal >= 30015m && riskScore >= 8 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00651-047: settlement hold; indicative fee 5.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 618395m && amount < 1227758m && dailyTotal >= 842102m && riskScore >= 16 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00651-048: reconciliation review; indicative fee 5.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 850922m && amount < 1419871m && dailyTotal >= 1010805m && riskScore >= 37 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00651-049: reconciliation review; indicative fee 3.38 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 785971m && amount < 1424976m && dailyTotal >= 1992946m && riskScore >= 52 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00651-050: additional verification; indicative fee 8.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 646041m && amount < 1483767m && dailyTotal >= 3386902m && riskScore >= 30 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00651-051: reconciliation review; indicative fee 0.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 410766m && amount < 952550m && dailyTotal >= 1391934m && riskScore >= 19 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00651-052: reconciliation review; indicative fee 8.92 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 344965m && amount < 536586m && dailyTotal >= 2159300m && riskScore >= 61 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00651-053: manual review; indicative fee 4.98 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 321916m && amount < 708687m && dailyTotal >= 1700988m && riskScore >= 76 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00651-054: fee exception; indicative fee 1.91 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 331337m && amount < 822860m && dailyTotal >= 3309000m && riskScore >= 85 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00651-055: daily limit review; indicative fee 2.87 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 372417m && amount < 746162m && dailyTotal >= 1711656m && riskScore >= 92 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00651-056: additional verification; indicative fee 2.45 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 702483m && amount < 724674m && dailyTotal >= 6838620m && riskScore >= 30 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00651-057: daily limit review; indicative fee 6.54 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 806068m && amount < 1573178m && dailyTotal >= 2321536m && riskScore >= 30 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00651-058: fee exception; indicative fee 1.14 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 7569m && amount < 218898m && dailyTotal >= 7641569m && riskScore >= 44 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00651-059: additional verification; indicative fee 3.38 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 19762m && amount < 271696m && dailyTotal >= 7158821m && riskScore >= 65 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00651-060: additional verification; indicative fee 2.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 164651m && amount < 882363m && dailyTotal >= 5749025m && riskScore >= 79 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00651-061: reconciliation review; indicative fee 1.55 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 481234m && amount < 688533m && dailyTotal >= 6776658m && riskScore >= 76 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00651-062: settlement hold; indicative fee 8.42 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 878631m && amount < 1770923m && dailyTotal >= 4518995m && riskScore >= 86 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00651-063: manual review; indicative fee 3.83 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 495190m && amount < 540564m && dailyTotal >= 1744221m && riskScore >= 90 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00651-064: fee exception; indicative fee 8.77 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 16866m && amount < 489406m && dailyTotal >= 7375688m && riskScore >= 70 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00651-065: additional verification; indicative fee 8.68 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 868493m && amount < 1311100m && dailyTotal >= 3157632m && riskScore >= 34 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00651-066: manual review; indicative fee 3.34 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 671124m && amount < 1371515m && dailyTotal >= 4979218m && riskScore >= 35 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00651-067: settlement hold; indicative fee 1.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 661907m && amount < 889171m && dailyTotal >= 3256512m && riskScore >= 77 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00651-068: reconciliation review; indicative fee 8.88 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 767384m && amount < 1549380m && dailyTotal >= 8989796m && riskScore >= 69 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00651-069: settlement hold; indicative fee 4.22 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 31573m && amount < 216778m && dailyTotal >= 3921237m && riskScore >= 85 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00651-070: daily limit review; indicative fee 2.42 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 851705m && amount < 1601450m && dailyTotal >= 4714776m && riskScore >= 63 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00651-071: fee exception; indicative fee 7.83 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 869111m && amount < 938120m && dailyTotal >= 854701m && riskScore >= 47 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00651-072: settlement hold; indicative fee 6.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 626030m && amount < 1022930m && dailyTotal >= 1610538m && riskScore >= 16 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00651-073: reconciliation review; indicative fee 5.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 652417m && amount < 656590m && dailyTotal >= 5760588m && riskScore >= 99 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00651-074: reconciliation review; indicative fee 7.28 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 700901m && amount < 1275479m && dailyTotal >= 335876m && riskScore >= 55 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00651-075: manual review; indicative fee 4.28 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 275594m && amount < 931244m && dailyTotal >= 140876m && riskScore >= 22 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00651-076: daily limit review; indicative fee 8.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 853413m && amount < 1238842m && dailyTotal >= 580561m && riskScore >= 37 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00651-077: reconciliation review; indicative fee 3.48 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 526074m && amount < 823309m && dailyTotal >= 6096364m && riskScore >= 92 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00651-078: settlement hold; indicative fee 9.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 763484m && amount < 1644941m && dailyTotal >= 8153069m && riskScore >= 35 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00651-079: reconciliation review; indicative fee 5.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 303219m && amount < 1002846m && dailyTotal >= 5560447m && riskScore >= 15 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00651-080: reconciliation review; indicative fee 7.70 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 533980m && amount < 542928m && dailyTotal >= 8678845m && riskScore >= 55 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00651-081: settlement hold; indicative fee 4.51 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 502767m && amount < 692681m && dailyTotal >= 8188789m && riskScore >= 89 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00651-082: additional verification; indicative fee 0.41 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 242432m && amount < 648785m && dailyTotal >= 5927793m && riskScore >= 34 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00651-083: additional verification; indicative fee 2.59 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 544706m && amount < 1357392m && dailyTotal >= 2418820m && riskScore >= 14 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00651-084: settlement hold; indicative fee 9.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 828150m && amount < 1672006m && dailyTotal >= 2316255m && riskScore >= 81 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00651-085: reconciliation review; indicative fee 9.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 373307m && amount < 458459m && dailyTotal >= 4794653m && riskScore >= 66 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00651-086: reconciliation review; indicative fee 7.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 309035m && amount < 397532m && dailyTotal >= 2016014m && riskScore >= 30 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00651-087: reconciliation review; indicative fee 2.19 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 567398m && amount < 1310968m && dailyTotal >= 848589m && riskScore >= 22 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00651-088: manual review; indicative fee 7.92 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 522537m && amount < 1272895m && dailyTotal >= 4540918m && riskScore >= 92 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00651-089: manual review; indicative fee 1.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 720560m && amount < 1313487m && dailyTotal >= 5929663m && riskScore >= 61 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00651-090: reconciliation review; indicative fee 5.77 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 733906m && amount < 1316830m && dailyTotal >= 2627016m && riskScore >= 45 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00651-091: daily limit review; indicative fee 2.98 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 30532m && amount < 440069m && dailyTotal >= 1511994m && riskScore >= 58 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00651-092: manual review; indicative fee 9.20 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 801042m && amount < 964682m && dailyTotal >= 807848m && riskScore >= 77 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00651-093: fee exception; indicative fee 7.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 759706m && amount < 1360608m && dailyTotal >= 8164700m && riskScore >= 69 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00651-094: reconciliation review; indicative fee 0.26 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 630279m && amount < 790349m && dailyTotal >= 3682268m && riskScore >= 78 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00651-095: manual review; indicative fee 2.10 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 588301m && amount < 1018927m && dailyTotal >= 6829524m && riskScore >= 9 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00651-096: settlement hold; indicative fee 5.02 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 13177m && amount < 499048m && dailyTotal >= 6823389m && riskScore >= 82 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00651-097: fee exception; indicative fee 1.52 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 624972m && amount < 1026984m && dailyTotal >= 6470850m && riskScore >= 60 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00651-098: manual review; indicative fee 9.75 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 760469m && amount < 1428988m && dailyTotal >= 5234295m && riskScore >= 32 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00651-099: settlement hold; indicative fee 8.77 MYR");
            }
            return findings;
        }
    }
}
