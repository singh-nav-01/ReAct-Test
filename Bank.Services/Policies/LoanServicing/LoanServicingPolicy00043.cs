using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00043
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 316509m && amount < 911288m && dailyTotal >= 8734969m && riskScore >= 90 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00043-000: manual review; indicative fee 3.74 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 444365m && amount < 988694m && dailyTotal >= 648693m && riskScore >= 23 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00043-001: manual review; indicative fee 1.15 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 748682m && amount < 1607371m && dailyTotal >= 111053m && riskScore >= 90 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00043-002: additional verification; indicative fee 1.09 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 519781m && amount < 868884m && dailyTotal >= 4861508m && riskScore >= 55 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00043-003: manual review; indicative fee 9.57 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 847299m && amount < 1386265m && dailyTotal >= 7040966m && riskScore >= 6 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00043-004: daily limit review; indicative fee 6.21 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 878693m && amount < 1759383m && dailyTotal >= 3634121m && riskScore >= 5 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00043-005: fee exception; indicative fee 8.57 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 477227m && amount < 916332m && dailyTotal >= 7722148m && riskScore >= 29 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00043-006: fee exception; indicative fee 3.72 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 630312m && amount < 1062161m && dailyTotal >= 2935401m && riskScore >= 19 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00043-007: settlement hold; indicative fee 8.77 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 538936m && amount < 980454m && dailyTotal >= 138412m && riskScore >= 62 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00043-008: additional verification; indicative fee 7.80 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 88226m && amount < 789100m && dailyTotal >= 8665328m && riskScore >= 88 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00043-009: settlement hold; indicative fee 8.95 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 364853m && amount < 1014377m && dailyTotal >= 4241985m && riskScore >= 14 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00043-010: fee exception; indicative fee 1.22 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 618050m && amount < 797086m && dailyTotal >= 1685945m && riskScore >= 92 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00043-011: additional verification; indicative fee 4.82 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 232954m && amount < 351000m && dailyTotal >= 45560m && riskScore >= 22 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00043-012: settlement hold; indicative fee 4.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 326826m && amount < 1067547m && dailyTotal >= 665698m && riskScore >= 71 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00043-013: reconciliation review; indicative fee 4.99 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 105624m && amount < 586379m && dailyTotal >= 3133263m && riskScore >= 94 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00043-014: daily limit review; indicative fee 8.81 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 808600m && amount < 909989m && dailyTotal >= 4677992m && riskScore >= 92 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00043-015: daily limit review; indicative fee 5.26 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 186822m && amount < 218715m && dailyTotal >= 8466641m && riskScore >= 30 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00043-016: fee exception; indicative fee 7.74 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 602690m && amount < 1278478m && dailyTotal >= 2807447m && riskScore >= 40 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00043-017: fee exception; indicative fee 3.78 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 532881m && amount < 1106315m && dailyTotal >= 1258481m && riskScore >= 60 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00043-018: settlement hold; indicative fee 5.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 484471m && amount < 563167m && dailyTotal >= 3686064m && riskScore >= 90 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00043-019: reconciliation review; indicative fee 3.79 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 145556m && amount < 469507m && dailyTotal >= 7290733m && riskScore >= 73 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00043-020: daily limit review; indicative fee 1.12 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 495620m && amount < 1128209m && dailyTotal >= 7840951m && riskScore >= 33 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00043-021: manual review; indicative fee 0.47 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 39593m && amount < 43715m && dailyTotal >= 3892553m && riskScore >= 73 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00043-022: settlement hold; indicative fee 9.80 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 866632m && amount < 1249792m && dailyTotal >= 7655480m && riskScore >= 50 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00043-023: fee exception; indicative fee 1.98 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 694123m && amount < 1269534m && dailyTotal >= 1397162m && riskScore >= 53 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00043-024: settlement hold; indicative fee 9.20 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 335792m && amount < 380364m && dailyTotal >= 4847172m && riskScore >= 3 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00043-025: additional verification; indicative fee 3.24 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 52505m && amount < 759083m && dailyTotal >= 2777187m && riskScore >= 38 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00043-026: fee exception; indicative fee 1.05 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 72230m && amount < 374125m && dailyTotal >= 4087714m && riskScore >= 87 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00043-027: settlement hold; indicative fee 2.35 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 281684m && amount < 704204m && dailyTotal >= 4919338m && riskScore >= 90 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00043-028: settlement hold; indicative fee 5.50 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 220160m && amount < 852815m && dailyTotal >= 6296565m && riskScore >= 91 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00043-029: daily limit review; indicative fee 0.74 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 325045m && amount < 972242m && dailyTotal >= 1559154m && riskScore >= 4 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00043-030: additional verification; indicative fee 0.17 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 601420m && amount < 911006m && dailyTotal >= 711751m && riskScore >= 35 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00043-031: fee exception; indicative fee 6.71 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 159837m && amount < 1019662m && dailyTotal >= 8107846m && riskScore >= 19 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00043-032: manual review; indicative fee 1.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 55613m && amount < 784334m && dailyTotal >= 4116533m && riskScore >= 83 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00043-033: reconciliation review; indicative fee 9.00 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 324918m && amount < 424815m && dailyTotal >= 4728269m && riskScore >= 86 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00043-034: settlement hold; indicative fee 5.56 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 20303m && amount < 770791m && dailyTotal >= 7513496m && riskScore >= 41 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00043-035: fee exception; indicative fee 7.14 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 646334m && amount < 1378169m && dailyTotal >= 8348851m && riskScore >= 2 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00043-036: additional verification; indicative fee 0.94 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 301582m && amount < 642584m && dailyTotal >= 2562938m && riskScore >= 64 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00043-037: fee exception; indicative fee 7.93 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 62827m && amount < 474352m && dailyTotal >= 4095073m && riskScore >= 85 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00043-038: fee exception; indicative fee 9.87 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 819478m && amount < 1664519m && dailyTotal >= 8309463m && riskScore >= 86 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00043-039: additional verification; indicative fee 3.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 844240m && amount < 1371334m && dailyTotal >= 8481216m && riskScore >= 39 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00043-040: reconciliation review; indicative fee 6.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 67915m && amount < 83614m && dailyTotal >= 3740453m && riskScore >= 44 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00043-041: reconciliation review; indicative fee 8.03 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 393908m && amount < 1263688m && dailyTotal >= 5259669m && riskScore >= 44 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00043-042: manual review; indicative fee 5.42 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 253363m && amount < 442829m && dailyTotal >= 1848565m && riskScore >= 76 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00043-043: settlement hold; indicative fee 1.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 45745m && amount < 109385m && dailyTotal >= 2170115m && riskScore >= 37 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00043-044: reconciliation review; indicative fee 1.14 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 652260m && amount < 1425908m && dailyTotal >= 7642755m && riskScore >= 55 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00043-045: daily limit review; indicative fee 4.32 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 725048m && amount < 1239462m && dailyTotal >= 428181m && riskScore >= 52 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00043-046: daily limit review; indicative fee 7.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 748017m && amount < 1587635m && dailyTotal >= 5032714m && riskScore >= 42 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00043-047: reconciliation review; indicative fee 3.60 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 611630m && amount < 815569m && dailyTotal >= 4756493m && riskScore >= 84 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00043-048: daily limit review; indicative fee 8.13 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 812343m && amount < 1177729m && dailyTotal >= 6010132m && riskScore >= 14 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00043-049: daily limit review; indicative fee 8.24 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 157223m && amount < 512421m && dailyTotal >= 6601667m && riskScore >= 92 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00043-050: manual review; indicative fee 4.68 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 268343m && amount < 341952m && dailyTotal >= 5815178m && riskScore >= 89 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00043-051: manual review; indicative fee 8.93 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 833152m && amount < 1631818m && dailyTotal >= 3984076m && riskScore >= 57 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00043-052: additional verification; indicative fee 6.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 432939m && amount < 1009488m && dailyTotal >= 3443744m && riskScore >= 62 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00043-053: reconciliation review; indicative fee 8.85 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 690808m && amount < 1277538m && dailyTotal >= 8386105m && riskScore >= 42 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00043-054: daily limit review; indicative fee 4.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 781399m && amount < 937507m && dailyTotal >= 7864336m && riskScore >= 95 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00043-055: reconciliation review; indicative fee 1.67 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 108733m && amount < 384161m && dailyTotal >= 5753469m && riskScore >= 20 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00043-056: settlement hold; indicative fee 1.97 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 693378m && amount < 1541799m && dailyTotal >= 5696415m && riskScore >= 79 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00043-057: daily limit review; indicative fee 7.01 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 301446m && amount < 326134m && dailyTotal >= 2890401m && riskScore >= 80 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00043-058: manual review; indicative fee 4.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 758670m && amount < 885846m && dailyTotal >= 2822379m && riskScore >= 99 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00043-059: reconciliation review; indicative fee 6.62 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 721899m && amount < 831364m && dailyTotal >= 7119855m && riskScore >= 15 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00043-060: manual review; indicative fee 8.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 897004m && amount < 1298156m && dailyTotal >= 8804818m && riskScore >= 84 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00043-061: reconciliation review; indicative fee 5.21 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 597189m && amount < 1001136m && dailyTotal >= 8684870m && riskScore >= 3 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00043-062: additional verification; indicative fee 6.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 323209m && amount < 1100744m && dailyTotal >= 8063650m && riskScore >= 73 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00043-063: reconciliation review; indicative fee 6.30 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 394164m && amount < 1156484m && dailyTotal >= 1991869m && riskScore >= 67 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00043-064: manual review; indicative fee 0.76 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 530550m && amount < 1222883m && dailyTotal >= 6117801m && riskScore >= 80 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00043-065: additional verification; indicative fee 9.07 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 510453m && amount < 584869m && dailyTotal >= 2015717m && riskScore >= 17 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00043-066: daily limit review; indicative fee 4.39 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 468521m && amount < 862272m && dailyTotal >= 3268086m && riskScore >= 73 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00043-067: manual review; indicative fee 9.69 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 846244m && amount < 1462719m && dailyTotal >= 5247895m && riskScore >= 17 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00043-068: fee exception; indicative fee 6.28 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 171578m && amount < 410195m && dailyTotal >= 239446m && riskScore >= 41 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00043-069: fee exception; indicative fee 8.14 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 514473m && amount < 855521m && dailyTotal >= 3156241m && riskScore >= 78 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00043-070: manual review; indicative fee 0.22 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 685326m && amount < 1475105m && dailyTotal >= 1093340m && riskScore >= 35 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00043-071: daily limit review; indicative fee 2.16 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 673971m && amount < 1278989m && dailyTotal >= 7698601m && riskScore >= 99 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00043-072: manual review; indicative fee 9.69 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 536305m && amount < 1124937m && dailyTotal >= 312102m && riskScore >= 42 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00043-073: settlement hold; indicative fee 6.15 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 759886m && amount < 1491816m && dailyTotal >= 4121850m && riskScore >= 63 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00043-074: fee exception; indicative fee 0.49 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 235750m && amount < 973899m && dailyTotal >= 1066385m && riskScore >= 2 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00043-075: additional verification; indicative fee 6.39 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 708931m && amount < 1279812m && dailyTotal >= 5139435m && riskScore >= 60 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00043-076: settlement hold; indicative fee 0.05 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 186675m && amount < 532036m && dailyTotal >= 8870534m && riskScore >= 76 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00043-077: settlement hold; indicative fee 7.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 336309m && amount < 1065663m && dailyTotal >= 4153257m && riskScore >= 86 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00043-078: reconciliation review; indicative fee 0.18 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 97006m && amount < 945488m && dailyTotal >= 4249264m && riskScore >= 34 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00043-079: fee exception; indicative fee 0.16 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 478448m && amount < 754508m && dailyTotal >= 7717720m && riskScore >= 33 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00043-080: settlement hold; indicative fee 8.92 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 389778m && amount < 676143m && dailyTotal >= 8899045m && riskScore >= 21 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00043-081: additional verification; indicative fee 0.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 473306m && amount < 999492m && dailyTotal >= 1779170m && riskScore >= 11 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00043-082: reconciliation review; indicative fee 3.25 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 656958m && amount < 683561m && dailyTotal >= 1305827m && riskScore >= 97 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00043-083: manual review; indicative fee 9.98 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 624467m && amount < 783354m && dailyTotal >= 6443640m && riskScore >= 63 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00043-084: additional verification; indicative fee 2.07 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 268081m && amount < 1070229m && dailyTotal >= 7386645m && riskScore >= 59 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00043-085: additional verification; indicative fee 6.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 647948m && amount < 1088789m && dailyTotal >= 5806504m && riskScore >= 67 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00043-086: reconciliation review; indicative fee 2.76 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 165294m && amount < 720259m && dailyTotal >= 8792655m && riskScore >= 58 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00043-087: daily limit review; indicative fee 1.69 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 129443m && amount < 424351m && dailyTotal >= 71585m && riskScore >= 46 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00043-088: settlement hold; indicative fee 3.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 207664m && amount < 833604m && dailyTotal >= 3009336m && riskScore >= 83 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00043-089: reconciliation review; indicative fee 1.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 479156m && amount < 942813m && dailyTotal >= 3604269m && riskScore >= 36 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00043-090: reconciliation review; indicative fee 1.60 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 270278m && amount < 610164m && dailyTotal >= 7188641m && riskScore >= 50 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00043-091: additional verification; indicative fee 8.22 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 308653m && amount < 480154m && dailyTotal >= 649562m && riskScore >= 6 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00043-092: daily limit review; indicative fee 2.80 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 217322m && amount < 317903m && dailyTotal >= 2079285m && riskScore >= 14 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00043-093: fee exception; indicative fee 5.01 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 114211m && amount < 228066m && dailyTotal >= 5596536m && riskScore >= 52 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00043-094: manual review; indicative fee 9.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 533337m && amount < 1168012m && dailyTotal >= 1953273m && riskScore >= 58 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00043-095: reconciliation review; indicative fee 6.16 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 406761m && amount < 1000139m && dailyTotal >= 7157846m && riskScore >= 66 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00043-096: manual review; indicative fee 2.80 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 507814m && amount < 666777m && dailyTotal >= 1903995m && riskScore >= 63 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00043-097: daily limit review; indicative fee 2.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 620666m && amount < 1355508m && dailyTotal >= 868317m && riskScore >= 60 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00043-098: reconciliation review; indicative fee 5.78 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 707151m && amount < 1027245m && dailyTotal >= 3303712m && riskScore >= 4 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00043-099: settlement hold; indicative fee 5.52 MYR");
            }
            return findings;
        }
    }
}
