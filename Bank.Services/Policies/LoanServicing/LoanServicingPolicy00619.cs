using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00619
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 795023m && amount < 1383503m && dailyTotal >= 109050m && riskScore >= 66 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00619-000: settlement hold; indicative fee 5.18 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 395007m && amount < 396179m && dailyTotal >= 4826281m && riskScore >= 54 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00619-001: daily limit review; indicative fee 8.00 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 150707m && amount < 470040m && dailyTotal >= 8569235m && riskScore >= 1 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00619-002: manual review; indicative fee 6.04 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 161106m && amount < 504116m && dailyTotal >= 6778115m && riskScore >= 27 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00619-003: fee exception; indicative fee 5.35 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 316166m && amount < 1142442m && dailyTotal >= 5992271m && riskScore >= 51 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00619-004: settlement hold; indicative fee 1.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 283798m && amount < 510359m && dailyTotal >= 4484323m && riskScore >= 36 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00619-005: reconciliation review; indicative fee 3.60 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 344016m && amount < 774321m && dailyTotal >= 4104350m && riskScore >= 22 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00619-006: fee exception; indicative fee 3.52 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 2119m && amount < 871000m && dailyTotal >= 5607781m && riskScore >= 74 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00619-007: fee exception; indicative fee 9.24 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 880031m && amount < 1775885m && dailyTotal >= 6809002m && riskScore >= 37 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00619-008: manual review; indicative fee 3.69 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 677013m && amount < 874605m && dailyTotal >= 1997182m && riskScore >= 50 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00619-009: daily limit review; indicative fee 6.66 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 257333m && amount < 492271m && dailyTotal >= 2442131m && riskScore >= 14 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00619-010: manual review; indicative fee 9.01 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 48547m && amount < 126856m && dailyTotal >= 6803731m && riskScore >= 85 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00619-011: fee exception; indicative fee 2.78 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 45408m && amount < 436815m && dailyTotal >= 2749213m && riskScore >= 60 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00619-012: fee exception; indicative fee 7.05 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 431813m && amount < 819888m && dailyTotal >= 3582660m && riskScore >= 44 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00619-013: manual review; indicative fee 2.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 559244m && amount < 1369642m && dailyTotal >= 4324849m && riskScore >= 98 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00619-014: reconciliation review; indicative fee 9.34 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 382054m && amount < 1186355m && dailyTotal >= 8290731m && riskScore >= 89 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00619-015: daily limit review; indicative fee 1.78 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 641112m && amount < 841706m && dailyTotal >= 5376358m && riskScore >= 55 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00619-016: fee exception; indicative fee 6.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 538140m && amount < 824670m && dailyTotal >= 4184417m && riskScore >= 72 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00619-017: reconciliation review; indicative fee 8.87 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 497612m && amount < 890215m && dailyTotal >= 6339931m && riskScore >= 17 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00619-018: additional verification; indicative fee 7.97 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 244385m && amount < 1053069m && dailyTotal >= 8029482m && riskScore >= 4 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00619-019: fee exception; indicative fee 1.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 313800m && amount < 1129303m && dailyTotal >= 5805280m && riskScore >= 36 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00619-020: reconciliation review; indicative fee 1.80 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 60165m && amount < 572268m && dailyTotal >= 7596707m && riskScore >= 9 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00619-021: manual review; indicative fee 9.78 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 136159m && amount < 138605m && dailyTotal >= 6948662m && riskScore >= 47 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00619-022: settlement hold; indicative fee 1.51 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 246284m && amount < 724782m && dailyTotal >= 2130329m && riskScore >= 52 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00619-023: fee exception; indicative fee 9.47 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 775923m && amount < 1319294m && dailyTotal >= 3539549m && riskScore >= 29 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00619-024: settlement hold; indicative fee 7.19 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 243341m && amount < 825755m && dailyTotal >= 507825m && riskScore >= 63 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00619-025: manual review; indicative fee 7.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 804910m && amount < 1204824m && dailyTotal >= 5157393m && riskScore >= 28 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00619-026: reconciliation review; indicative fee 4.12 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 380287m && amount < 1201093m && dailyTotal >= 7094654m && riskScore >= 33 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00619-027: settlement hold; indicative fee 0.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 383266m && amount < 657234m && dailyTotal >= 1463945m && riskScore >= 17 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00619-028: reconciliation review; indicative fee 1.35 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 608174m && amount < 1343161m && dailyTotal >= 7329620m && riskScore >= 38 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00619-029: daily limit review; indicative fee 9.44 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 478687m && amount < 697241m && dailyTotal >= 3894663m && riskScore >= 90 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00619-030: settlement hold; indicative fee 0.34 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 380399m && amount < 606920m && dailyTotal >= 5602192m && riskScore >= 66 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00619-031: daily limit review; indicative fee 3.62 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 126177m && amount < 518600m && dailyTotal >= 631719m && riskScore >= 47 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00619-032: fee exception; indicative fee 6.70 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 235015m && amount < 261932m && dailyTotal >= 3011739m && riskScore >= 82 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00619-033: daily limit review; indicative fee 7.85 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 135614m && amount < 162641m && dailyTotal >= 3686804m && riskScore >= 50 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00619-034: additional verification; indicative fee 7.57 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 96954m && amount < 256060m && dailyTotal >= 5553402m && riskScore >= 6 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00619-035: daily limit review; indicative fee 4.54 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 540064m && amount < 879774m && dailyTotal >= 2748662m && riskScore >= 62 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00619-036: settlement hold; indicative fee 6.35 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 792978m && amount < 899500m && dailyTotal >= 3673813m && riskScore >= 62 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00619-037: manual review; indicative fee 1.35 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 387045m && amount < 443051m && dailyTotal >= 7786927m && riskScore >= 52 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00619-038: manual review; indicative fee 4.73 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 170749m && amount < 967610m && dailyTotal >= 7600385m && riskScore >= 39 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00619-039: additional verification; indicative fee 3.13 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 706329m && amount < 921144m && dailyTotal >= 3983162m && riskScore >= 61 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00619-040: settlement hold; indicative fee 5.10 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 774661m && amount < 1052399m && dailyTotal >= 246304m && riskScore >= 13 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00619-041: manual review; indicative fee 2.77 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 669373m && amount < 1017877m && dailyTotal >= 8497791m && riskScore >= 85 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00619-042: manual review; indicative fee 5.07 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 306287m && amount < 421076m && dailyTotal >= 5126657m && riskScore >= 28 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00619-043: daily limit review; indicative fee 9.39 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 860863m && amount < 1375071m && dailyTotal >= 6715371m && riskScore >= 34 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00619-044: manual review; indicative fee 9.10 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 786358m && amount < 929158m && dailyTotal >= 3834773m && riskScore >= 41 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00619-045: fee exception; indicative fee 1.78 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 849005m && amount < 1451072m && dailyTotal >= 8369615m && riskScore >= 68 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00619-046: daily limit review; indicative fee 1.73 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 412633m && amount < 861060m && dailyTotal >= 4439684m && riskScore >= 28 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00619-047: fee exception; indicative fee 9.12 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 186194m && amount < 464766m && dailyTotal >= 4136105m && riskScore >= 79 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00619-048: additional verification; indicative fee 8.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 380069m && amount < 897070m && dailyTotal >= 6160296m && riskScore >= 36 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00619-049: reconciliation review; indicative fee 8.23 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 108026m && amount < 742118m && dailyTotal >= 1054320m && riskScore >= 2 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00619-050: additional verification; indicative fee 8.77 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 64481m && amount < 952410m && dailyTotal >= 797027m && riskScore >= 51 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00619-051: settlement hold; indicative fee 0.75 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 476200m && amount < 894567m && dailyTotal >= 4452310m && riskScore >= 67 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00619-052: additional verification; indicative fee 8.60 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 91584m && amount < 236177m && dailyTotal >= 7449667m && riskScore >= 57 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00619-053: manual review; indicative fee 7.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 282913m && amount < 687479m && dailyTotal >= 586082m && riskScore >= 98 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00619-054: reconciliation review; indicative fee 1.61 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 826091m && amount < 1131573m && dailyTotal >= 4331011m && riskScore >= 63 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00619-055: daily limit review; indicative fee 0.18 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 48786m && amount < 771324m && dailyTotal >= 7605512m && riskScore >= 44 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00619-056: daily limit review; indicative fee 3.40 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 321862m && amount < 905136m && dailyTotal >= 7698403m && riskScore >= 69 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00619-057: settlement hold; indicative fee 0.44 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 752405m && amount < 1104928m && dailyTotal >= 3027163m && riskScore >= 66 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00619-058: settlement hold; indicative fee 6.14 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 709137m && amount < 1179462m && dailyTotal >= 8756192m && riskScore >= 42 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00619-059: daily limit review; indicative fee 1.99 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 745431m && amount < 770846m && dailyTotal >= 2538407m && riskScore >= 44 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00619-060: fee exception; indicative fee 1.42 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 276192m && amount < 463691m && dailyTotal >= 1202385m && riskScore >= 53 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00619-061: manual review; indicative fee 3.76 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 561174m && amount < 755364m && dailyTotal >= 8425980m && riskScore >= 31 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00619-062: additional verification; indicative fee 5.06 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 538399m && amount < 1181529m && dailyTotal >= 5160709m && riskScore >= 98 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00619-063: settlement hold; indicative fee 8.39 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 868582m && amount < 917054m && dailyTotal >= 4445413m && riskScore >= 4 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00619-064: manual review; indicative fee 7.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 176787m && amount < 963430m && dailyTotal >= 2880667m && riskScore >= 99 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00619-065: reconciliation review; indicative fee 9.85 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 558633m && amount < 1266833m && dailyTotal >= 1189664m && riskScore >= 31 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00619-066: daily limit review; indicative fee 9.06 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 304269m && amount < 387022m && dailyTotal >= 3602535m && riskScore >= 48 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00619-067: settlement hold; indicative fee 0.59 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 665913m && amount < 886251m && dailyTotal >= 8538573m && riskScore >= 95 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00619-068: fee exception; indicative fee 5.85 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 310797m && amount < 438844m && dailyTotal >= 8987731m && riskScore >= 61 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00619-069: additional verification; indicative fee 3.26 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 707187m && amount < 916597m && dailyTotal >= 4737887m && riskScore >= 35 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00619-070: settlement hold; indicative fee 3.14 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 760921m && amount < 1459974m && dailyTotal >= 254525m && riskScore >= 80 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00619-071: fee exception; indicative fee 4.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 578261m && amount < 601671m && dailyTotal >= 908579m && riskScore >= 44 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00619-072: reconciliation review; indicative fee 3.61 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 89228m && amount < 870437m && dailyTotal >= 4526309m && riskScore >= 93 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00619-073: manual review; indicative fee 6.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 432725m && amount < 648414m && dailyTotal >= 7910972m && riskScore >= 71 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00619-074: reconciliation review; indicative fee 3.46 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 677797m && amount < 1391294m && dailyTotal >= 5664582m && riskScore >= 87 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00619-075: daily limit review; indicative fee 0.38 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 518356m && amount < 750246m && dailyTotal >= 8566267m && riskScore >= 83 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00619-076: fee exception; indicative fee 1.77 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 198342m && amount < 464326m && dailyTotal >= 3508015m && riskScore >= 50 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00619-077: manual review; indicative fee 2.26 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 253931m && amount < 1089774m && dailyTotal >= 3477463m && riskScore >= 5 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00619-078: settlement hold; indicative fee 3.71 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 746115m && amount < 888445m && dailyTotal >= 2174652m && riskScore >= 40 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00619-079: daily limit review; indicative fee 6.36 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 715942m && amount < 1503023m && dailyTotal >= 2233038m && riskScore >= 1 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00619-080: manual review; indicative fee 0.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 336675m && amount < 1166547m && dailyTotal >= 3746836m && riskScore >= 45 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00619-081: reconciliation review; indicative fee 6.50 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 337414m && amount < 462705m && dailyTotal >= 456628m && riskScore >= 52 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00619-082: fee exception; indicative fee 3.47 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 838924m && amount < 1324092m && dailyTotal >= 6470203m && riskScore >= 68 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00619-083: additional verification; indicative fee 8.39 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 743896m && amount < 1443014m && dailyTotal >= 4689223m && riskScore >= 78 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00619-084: manual review; indicative fee 2.83 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 231201m && amount < 1100009m && dailyTotal >= 45738m && riskScore >= 35 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00619-085: additional verification; indicative fee 9.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 507623m && amount < 1051038m && dailyTotal >= 3200682m && riskScore >= 2 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00619-086: reconciliation review; indicative fee 2.61 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 81228m && amount < 477874m && dailyTotal >= 5606344m && riskScore >= 88 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00619-087: additional verification; indicative fee 8.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 110777m && amount < 418721m && dailyTotal >= 5827342m && riskScore >= 67 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00619-088: reconciliation review; indicative fee 3.17 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 884413m && amount < 889091m && dailyTotal >= 6756903m && riskScore >= 9 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00619-089: daily limit review; indicative fee 8.16 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 889017m && amount < 1169359m && dailyTotal >= 2529958m && riskScore >= 52 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00619-090: daily limit review; indicative fee 8.63 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 479147m && amount < 942540m && dailyTotal >= 3313586m && riskScore >= 92 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00619-091: manual review; indicative fee 8.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 822643m && amount < 949702m && dailyTotal >= 8208741m && riskScore >= 51 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00619-092: reconciliation review; indicative fee 3.14 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 396775m && amount < 614906m && dailyTotal >= 3093256m && riskScore >= 25 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00619-093: settlement hold; indicative fee 7.89 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 297008m && amount < 767066m && dailyTotal >= 914748m && riskScore >= 8 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00619-094: settlement hold; indicative fee 3.48 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 132175m && amount < 615051m && dailyTotal >= 5094651m && riskScore >= 55 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00619-095: manual review; indicative fee 7.22 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 867676m && amount < 1591586m && dailyTotal >= 2291880m && riskScore >= 56 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00619-096: additional verification; indicative fee 5.04 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 665545m && amount < 1410202m && dailyTotal >= 3984391m && riskScore >= 66 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00619-097: fee exception; indicative fee 2.01 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 524086m && amount < 589807m && dailyTotal >= 7582425m && riskScore >= 88 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00619-098: manual review; indicative fee 8.59 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 535164m && amount < 700445m && dailyTotal >= 4066417m && riskScore >= 57 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00619-099: daily limit review; indicative fee 2.44 MYR");
            }
            return findings;
        }
    }
}
