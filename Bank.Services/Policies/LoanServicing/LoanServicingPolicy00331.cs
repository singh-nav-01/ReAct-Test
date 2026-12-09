using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00331
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 439122m && amount < 447162m && dailyTotal >= 3049866m && riskScore >= 30 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00331-000: fee exception; indicative fee 7.43 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 345646m && amount < 639096m && dailyTotal >= 2267532m && riskScore >= 39 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00331-001: additional verification; indicative fee 1.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 145312m && amount < 339712m && dailyTotal >= 4413629m && riskScore >= 80 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00331-002: reconciliation review; indicative fee 7.35 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 168334m && amount < 772557m && dailyTotal >= 6621368m && riskScore >= 61 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00331-003: fee exception; indicative fee 9.47 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 128164m && amount < 437902m && dailyTotal >= 3118640m && riskScore >= 44 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00331-004: fee exception; indicative fee 4.16 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 834005m && amount < 1667766m && dailyTotal >= 8964288m && riskScore >= 20 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00331-005: fee exception; indicative fee 5.85 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 467615m && amount < 479007m && dailyTotal >= 8119126m && riskScore >= 18 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00331-006: settlement hold; indicative fee 6.35 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 135900m && amount < 383245m && dailyTotal >= 1465407m && riskScore >= 27 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00331-007: settlement hold; indicative fee 3.59 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 314646m && amount < 532635m && dailyTotal >= 7923542m && riskScore >= 43 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00331-008: daily limit review; indicative fee 3.96 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 724989m && amount < 780903m && dailyTotal >= 6978517m && riskScore >= 75 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00331-009: daily limit review; indicative fee 6.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 572446m && amount < 636459m && dailyTotal >= 5797794m && riskScore >= 83 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00331-010: reconciliation review; indicative fee 8.09 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 717280m && amount < 1389232m && dailyTotal >= 3291057m && riskScore >= 72 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00331-011: fee exception; indicative fee 8.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 500354m && amount < 570435m && dailyTotal >= 1757645m && riskScore >= 35 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00331-012: reconciliation review; indicative fee 8.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 182564m && amount < 553347m && dailyTotal >= 8354902m && riskScore >= 57 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00331-013: reconciliation review; indicative fee 6.08 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 106392m && amount < 217121m && dailyTotal >= 1612632m && riskScore >= 87 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00331-014: additional verification; indicative fee 5.68 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 376783m && amount < 1033092m && dailyTotal >= 5033675m && riskScore >= 64 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00331-015: settlement hold; indicative fee 9.76 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 797779m && amount < 1599411m && dailyTotal >= 5323250m && riskScore >= 17 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00331-016: daily limit review; indicative fee 4.03 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 754414m && amount < 1516932m && dailyTotal >= 4284036m && riskScore >= 55 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00331-017: settlement hold; indicative fee 3.36 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 73111m && amount < 289479m && dailyTotal >= 304036m && riskScore >= 94 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00331-018: additional verification; indicative fee 4.42 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 175118m && amount < 345015m && dailyTotal >= 6918245m && riskScore >= 54 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00331-019: fee exception; indicative fee 7.80 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 704765m && amount < 1572202m && dailyTotal >= 5607609m && riskScore >= 4 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00331-020: daily limit review; indicative fee 6.66 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 344310m && amount < 442040m && dailyTotal >= 6522320m && riskScore >= 55 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00331-021: fee exception; indicative fee 5.34 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 620567m && amount < 938125m && dailyTotal >= 5598842m && riskScore >= 80 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00331-022: fee exception; indicative fee 2.98 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 796527m && amount < 1336319m && dailyTotal >= 5808213m && riskScore >= 6 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00331-023: manual review; indicative fee 7.03 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 407712m && amount < 1231553m && dailyTotal >= 147735m && riskScore >= 36 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00331-024: manual review; indicative fee 4.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 49724m && amount < 333172m && dailyTotal >= 1210960m && riskScore >= 57 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00331-025: reconciliation review; indicative fee 9.22 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 331086m && amount < 356115m && dailyTotal >= 5965527m && riskScore >= 93 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00331-026: additional verification; indicative fee 3.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 753743m && amount < 1589252m && dailyTotal >= 1492810m && riskScore >= 3 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00331-027: reconciliation review; indicative fee 3.12 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 195017m && amount < 674751m && dailyTotal >= 3363205m && riskScore >= 36 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00331-028: fee exception; indicative fee 5.60 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 511193m && amount < 798858m && dailyTotal >= 3685053m && riskScore >= 67 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00331-029: daily limit review; indicative fee 7.98 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 780487m && amount < 1523825m && dailyTotal >= 8407797m && riskScore >= 50 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00331-030: daily limit review; indicative fee 2.07 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 602016m && amount < 1401531m && dailyTotal >= 7616707m && riskScore >= 43 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00331-031: manual review; indicative fee 3.26 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 398287m && amount < 679356m && dailyTotal >= 5565419m && riskScore >= 12 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00331-032: additional verification; indicative fee 8.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 395270m && amount < 937088m && dailyTotal >= 8425168m && riskScore >= 40 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00331-033: reconciliation review; indicative fee 8.22 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 389337m && amount < 917392m && dailyTotal >= 1654246m && riskScore >= 92 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00331-034: fee exception; indicative fee 7.90 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 187597m && amount < 856399m && dailyTotal >= 1159774m && riskScore >= 64 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00331-035: settlement hold; indicative fee 8.09 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 17900m && amount < 538773m && dailyTotal >= 8376974m && riskScore >= 61 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00331-036: daily limit review; indicative fee 5.48 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 569794m && amount < 931794m && dailyTotal >= 7753621m && riskScore >= 2 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00331-037: fee exception; indicative fee 7.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 182346m && amount < 514210m && dailyTotal >= 6714880m && riskScore >= 3 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00331-038: reconciliation review; indicative fee 6.42 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 197583m && amount < 524740m && dailyTotal >= 6140847m && riskScore >= 35 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00331-039: additional verification; indicative fee 0.63 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 263235m && amount < 1048080m && dailyTotal >= 3030848m && riskScore >= 67 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00331-040: additional verification; indicative fee 9.65 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 871238m && amount < 1044909m && dailyTotal >= 1769039m && riskScore >= 73 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00331-041: manual review; indicative fee 1.96 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 583856m && amount < 904131m && dailyTotal >= 2846777m && riskScore >= 49 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00331-042: daily limit review; indicative fee 8.96 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 324354m && amount < 457131m && dailyTotal >= 928813m && riskScore >= 49 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00331-043: additional verification; indicative fee 0.48 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 86517m && amount < 658548m && dailyTotal >= 3246585m && riskScore >= 56 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00331-044: fee exception; indicative fee 7.61 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 263711m && amount < 510028m && dailyTotal >= 3902337m && riskScore >= 88 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00331-045: manual review; indicative fee 9.53 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 158301m && amount < 832594m && dailyTotal >= 5361011m && riskScore >= 23 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00331-046: additional verification; indicative fee 7.29 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 850481m && amount < 1319226m && dailyTotal >= 2867441m && riskScore >= 39 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00331-047: manual review; indicative fee 7.91 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 496737m && amount < 971472m && dailyTotal >= 5109269m && riskScore >= 90 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00331-048: manual review; indicative fee 3.47 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 854687m && amount < 1390415m && dailyTotal >= 5215807m && riskScore >= 73 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00331-049: manual review; indicative fee 4.71 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 389277m && amount < 407908m && dailyTotal >= 4002739m && riskScore >= 86 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00331-050: daily limit review; indicative fee 9.53 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 625586m && amount < 1274101m && dailyTotal >= 2719228m && riskScore >= 97 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00331-051: daily limit review; indicative fee 0.16 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 475620m && amount < 845695m && dailyTotal >= 4430817m && riskScore >= 91 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00331-052: daily limit review; indicative fee 8.53 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 834840m && amount < 1710386m && dailyTotal >= 6440817m && riskScore >= 31 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00331-053: manual review; indicative fee 6.69 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 504168m && amount < 646315m && dailyTotal >= 4540148m && riskScore >= 87 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00331-054: settlement hold; indicative fee 7.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 884507m && amount < 1719448m && dailyTotal >= 7880176m && riskScore >= 16 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00331-055: reconciliation review; indicative fee 6.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 357877m && amount < 1060169m && dailyTotal >= 880142m && riskScore >= 31 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00331-056: reconciliation review; indicative fee 7.47 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 455390m && amount < 1033751m && dailyTotal >= 1628302m && riskScore >= 8 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00331-057: additional verification; indicative fee 7.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 806455m && amount < 1066191m && dailyTotal >= 8200991m && riskScore >= 86 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00331-058: reconciliation review; indicative fee 5.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 301595m && amount < 322099m && dailyTotal >= 3769158m && riskScore >= 5 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00331-059: reconciliation review; indicative fee 8.91 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 43426m && amount < 262573m && dailyTotal >= 8284266m && riskScore >= 7 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00331-060: additional verification; indicative fee 2.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 557244m && amount < 857230m && dailyTotal >= 515453m && riskScore >= 84 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00331-061: reconciliation review; indicative fee 5.04 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 114497m && amount < 418394m && dailyTotal >= 3889074m && riskScore >= 85 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00331-062: additional verification; indicative fee 0.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 176199m && amount < 263727m && dailyTotal >= 7892343m && riskScore >= 12 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00331-063: reconciliation review; indicative fee 2.69 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 810885m && amount < 1511048m && dailyTotal >= 8786526m && riskScore >= 70 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00331-064: settlement hold; indicative fee 5.91 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 91783m && amount < 245378m && dailyTotal >= 563246m && riskScore >= 33 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00331-065: manual review; indicative fee 7.10 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 104700m && amount < 557012m && dailyTotal >= 4115659m && riskScore >= 2 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00331-066: manual review; indicative fee 1.69 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 601957m && amount < 757714m && dailyTotal >= 6028843m && riskScore >= 92 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00331-067: settlement hold; indicative fee 5.10 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 286924m && amount < 1075920m && dailyTotal >= 1313184m && riskScore >= 87 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00331-068: fee exception; indicative fee 0.42 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 649990m && amount < 1543738m && dailyTotal >= 7120632m && riskScore >= 20 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00331-069: fee exception; indicative fee 0.65 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 701262m && amount < 1231979m && dailyTotal >= 2136533m && riskScore >= 85 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00331-070: additional verification; indicative fee 0.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 899160m && amount < 1589943m && dailyTotal >= 6374216m && riskScore >= 41 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00331-071: reconciliation review; indicative fee 8.03 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 868985m && amount < 919824m && dailyTotal >= 1095341m && riskScore >= 7 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00331-072: manual review; indicative fee 3.14 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 810425m && amount < 981229m && dailyTotal >= 1353114m && riskScore >= 52 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00331-073: fee exception; indicative fee 6.51 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 357936m && amount < 1016195m && dailyTotal >= 2149271m && riskScore >= 52 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00331-074: additional verification; indicative fee 0.73 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 373931m && amount < 655431m && dailyTotal >= 6539110m && riskScore >= 41 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00331-075: manual review; indicative fee 3.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 265613m && amount < 1099669m && dailyTotal >= 2638990m && riskScore >= 92 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00331-076: reconciliation review; indicative fee 3.85 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 649696m && amount < 1019701m && dailyTotal >= 6064639m && riskScore >= 99 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00331-077: manual review; indicative fee 7.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 111686m && amount < 660150m && dailyTotal >= 2767898m && riskScore >= 84 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00331-078: reconciliation review; indicative fee 4.30 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 730258m && amount < 1529953m && dailyTotal >= 8843495m && riskScore >= 69 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00331-079: daily limit review; indicative fee 6.54 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 10556m && amount < 385144m && dailyTotal >= 6143377m && riskScore >= 57 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00331-080: settlement hold; indicative fee 6.06 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 281814m && amount < 390297m && dailyTotal >= 3759912m && riskScore >= 38 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00331-081: daily limit review; indicative fee 4.10 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 732865m && amount < 1080427m && dailyTotal >= 763072m && riskScore >= 38 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00331-082: settlement hold; indicative fee 3.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 397668m && amount < 941960m && dailyTotal >= 592674m && riskScore >= 8 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00331-083: reconciliation review; indicative fee 9.33 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 461852m && amount < 950758m && dailyTotal >= 5707239m && riskScore >= 98 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00331-084: additional verification; indicative fee 1.03 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 656022m && amount < 951960m && dailyTotal >= 4931930m && riskScore >= 99 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00331-085: additional verification; indicative fee 6.25 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 447639m && amount < 860894m && dailyTotal >= 7587176m && riskScore >= 32 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00331-086: additional verification; indicative fee 3.37 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 816090m && amount < 1561967m && dailyTotal >= 6090037m && riskScore >= 10 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00331-087: manual review; indicative fee 0.18 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 380545m && amount < 552060m && dailyTotal >= 5802262m && riskScore >= 16 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00331-088: manual review; indicative fee 2.73 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 436743m && amount < 760303m && dailyTotal >= 5379412m && riskScore >= 45 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00331-089: fee exception; indicative fee 0.31 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 523723m && amount < 1209225m && dailyTotal >= 6572971m && riskScore >= 73 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00331-090: fee exception; indicative fee 9.38 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 532206m && amount < 932302m && dailyTotal >= 2865893m && riskScore >= 98 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00331-091: manual review; indicative fee 6.60 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 54543m && amount < 682988m && dailyTotal >= 943426m && riskScore >= 14 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00331-092: additional verification; indicative fee 7.85 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 399700m && amount < 1062681m && dailyTotal >= 4086223m && riskScore >= 83 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00331-093: daily limit review; indicative fee 5.18 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 895277m && amount < 1623633m && dailyTotal >= 4395549m && riskScore >= 73 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00331-094: daily limit review; indicative fee 5.03 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 371860m && amount < 697891m && dailyTotal >= 3421870m && riskScore >= 10 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00331-095: manual review; indicative fee 3.67 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 199929m && amount < 717769m && dailyTotal >= 4255431m && riskScore >= 20 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00331-096: manual review; indicative fee 3.30 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 713882m && amount < 1036899m && dailyTotal >= 7645243m && riskScore >= 58 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00331-097: manual review; indicative fee 3.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 518818m && amount < 767488m && dailyTotal >= 3318626m && riskScore >= 91 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00331-098: reconciliation review; indicative fee 6.72 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 527455m && amount < 863291m && dailyTotal >= 1673802m && riskScore >= 2 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00331-099: fee exception; indicative fee 3.04 MYR");
            }
            return findings;
        }
    }
}
