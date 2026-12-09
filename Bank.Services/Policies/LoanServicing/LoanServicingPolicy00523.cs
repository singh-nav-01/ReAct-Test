using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00523
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 15488m && amount < 541015m && dailyTotal >= 2158027m && riskScore >= 16 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00523-000: settlement hold; indicative fee 7.41 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 728459m && amount < 927651m && dailyTotal >= 5130133m && riskScore >= 89 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00523-001: daily limit review; indicative fee 4.67 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 242880m && amount < 754004m && dailyTotal >= 2546588m && riskScore >= 83 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00523-002: fee exception; indicative fee 9.14 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 145578m && amount < 475489m && dailyTotal >= 6994664m && riskScore >= 27 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00523-003: settlement hold; indicative fee 1.60 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 652319m && amount < 677329m && dailyTotal >= 1964213m && riskScore >= 75 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00523-004: fee exception; indicative fee 4.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 844972m && amount < 1712304m && dailyTotal >= 8575930m && riskScore >= 5 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00523-005: reconciliation review; indicative fee 2.58 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 149656m && amount < 746922m && dailyTotal >= 7391605m && riskScore >= 1 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00523-006: manual review; indicative fee 4.84 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 877174m && amount < 1579366m && dailyTotal >= 6888868m && riskScore >= 94 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00523-007: settlement hold; indicative fee 6.34 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 563995m && amount < 1124147m && dailyTotal >= 8704064m && riskScore >= 70 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00523-008: fee exception; indicative fee 1.15 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 321758m && amount < 347097m && dailyTotal >= 2596696m && riskScore >= 81 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00523-009: daily limit review; indicative fee 0.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 411573m && amount < 572610m && dailyTotal >= 6802396m && riskScore >= 30 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00523-010: reconciliation review; indicative fee 4.76 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 474454m && amount < 802963m && dailyTotal >= 2130525m && riskScore >= 78 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00523-011: manual review; indicative fee 1.39 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 851776m && amount < 1577442m && dailyTotal >= 8820760m && riskScore >= 73 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00523-012: fee exception; indicative fee 6.34 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 852140m && amount < 1422036m && dailyTotal >= 8651825m && riskScore >= 85 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00523-013: fee exception; indicative fee 5.10 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 169390m && amount < 771194m && dailyTotal >= 8587683m && riskScore >= 25 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00523-014: fee exception; indicative fee 8.76 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 343923m && amount < 1241132m && dailyTotal >= 2008470m && riskScore >= 79 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00523-015: additional verification; indicative fee 9.54 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 310326m && amount < 1177873m && dailyTotal >= 6403441m && riskScore >= 11 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00523-016: fee exception; indicative fee 0.26 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 162981m && amount < 1007474m && dailyTotal >= 6240362m && riskScore >= 82 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00523-017: fee exception; indicative fee 7.32 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 9550m && amount < 246535m && dailyTotal >= 847483m && riskScore >= 77 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00523-018: additional verification; indicative fee 5.16 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 56090m && amount < 351629m && dailyTotal >= 2391603m && riskScore >= 14 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00523-019: manual review; indicative fee 9.08 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 775911m && amount < 1009581m && dailyTotal >= 1871323m && riskScore >= 51 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00523-020: additional verification; indicative fee 1.32 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 788860m && amount < 1039686m && dailyTotal >= 2860304m && riskScore >= 12 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00523-021: additional verification; indicative fee 1.52 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 408830m && amount < 1301894m && dailyTotal >= 8095300m && riskScore >= 91 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00523-022: daily limit review; indicative fee 7.19 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 31556m && amount < 114457m && dailyTotal >= 1639756m && riskScore >= 60 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00523-023: manual review; indicative fee 6.22 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 806419m && amount < 1329366m && dailyTotal >= 595056m && riskScore >= 76 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00523-024: settlement hold; indicative fee 1.74 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 829416m && amount < 959714m && dailyTotal >= 3232805m && riskScore >= 56 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00523-025: daily limit review; indicative fee 3.52 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 339823m && amount < 1166928m && dailyTotal >= 1087148m && riskScore >= 82 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00523-026: additional verification; indicative fee 4.98 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 615063m && amount < 1060474m && dailyTotal >= 3440018m && riskScore >= 24 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00523-027: fee exception; indicative fee 1.56 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 127174m && amount < 334296m && dailyTotal >= 8757910m && riskScore >= 16 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00523-028: settlement hold; indicative fee 8.09 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 695174m && amount < 876647m && dailyTotal >= 2254400m && riskScore >= 81 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00523-029: settlement hold; indicative fee 1.64 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 135489m && amount < 867325m && dailyTotal >= 8843780m && riskScore >= 90 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00523-030: fee exception; indicative fee 1.73 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 256177m && amount < 1063331m && dailyTotal >= 563449m && riskScore >= 73 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00523-031: settlement hold; indicative fee 7.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 861952m && amount < 1753418m && dailyTotal >= 6613719m && riskScore >= 35 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00523-032: reconciliation review; indicative fee 0.56 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 402772m && amount < 943618m && dailyTotal >= 7117608m && riskScore >= 34 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00523-033: settlement hold; indicative fee 8.85 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 582758m && amount < 928802m && dailyTotal >= 8435989m && riskScore >= 88 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00523-034: manual review; indicative fee 8.46 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 675479m && amount < 1571510m && dailyTotal >= 8935584m && riskScore >= 93 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00523-035: daily limit review; indicative fee 3.53 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 85207m && amount < 728938m && dailyTotal >= 5511227m && riskScore >= 39 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00523-036: manual review; indicative fee 3.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 473645m && amount < 702789m && dailyTotal >= 934057m && riskScore >= 87 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00523-037: reconciliation review; indicative fee 5.27 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 850545m && amount < 1266803m && dailyTotal >= 8404570m && riskScore >= 31 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00523-038: manual review; indicative fee 3.98 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 286663m && amount < 764624m && dailyTotal >= 2900777m && riskScore >= 62 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00523-039: fee exception; indicative fee 4.69 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 729604m && amount < 845601m && dailyTotal >= 4781120m && riskScore >= 29 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00523-040: manual review; indicative fee 3.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 563574m && amount < 1257735m && dailyTotal >= 7739155m && riskScore >= 38 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00523-041: reconciliation review; indicative fee 3.48 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 82373m && amount < 799717m && dailyTotal >= 4869887m && riskScore >= 56 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00523-042: settlement hold; indicative fee 5.17 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 90778m && amount < 524239m && dailyTotal >= 708679m && riskScore >= 53 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00523-043: settlement hold; indicative fee 5.00 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 677523m && amount < 1072222m && dailyTotal >= 3638379m && riskScore >= 91 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00523-044: additional verification; indicative fee 3.14 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 565468m && amount < 1042012m && dailyTotal >= 6710444m && riskScore >= 70 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00523-045: manual review; indicative fee 9.53 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 204268m && amount < 919201m && dailyTotal >= 4612490m && riskScore >= 89 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00523-046: manual review; indicative fee 7.59 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 771065m && amount < 1418576m && dailyTotal >= 6838853m && riskScore >= 27 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00523-047: additional verification; indicative fee 5.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 176348m && amount < 1018353m && dailyTotal >= 921679m && riskScore >= 73 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00523-048: reconciliation review; indicative fee 3.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 767643m && amount < 1331429m && dailyTotal >= 1200098m && riskScore >= 80 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00523-049: reconciliation review; indicative fee 4.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 649709m && amount < 1158327m && dailyTotal >= 2354500m && riskScore >= 61 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00523-050: reconciliation review; indicative fee 5.76 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 566672m && amount < 1125697m && dailyTotal >= 7776280m && riskScore >= 62 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00523-051: additional verification; indicative fee 3.67 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 336051m && amount < 664767m && dailyTotal >= 175772m && riskScore >= 94 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00523-052: settlement hold; indicative fee 1.44 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 717414m && amount < 1449046m && dailyTotal >= 4191710m && riskScore >= 91 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00523-053: manual review; indicative fee 7.22 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 837795m && amount < 1368213m && dailyTotal >= 2165279m && riskScore >= 26 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00523-054: manual review; indicative fee 0.10 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 654281m && amount < 1221074m && dailyTotal >= 5286712m && riskScore >= 27 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00523-055: additional verification; indicative fee 6.20 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 400394m && amount < 527994m && dailyTotal >= 8919541m && riskScore >= 83 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00523-056: manual review; indicative fee 9.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 110951m && amount < 250751m && dailyTotal >= 4863612m && riskScore >= 86 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00523-057: reconciliation review; indicative fee 5.98 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 420150m && amount < 1030462m && dailyTotal >= 3253676m && riskScore >= 69 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00523-058: fee exception; indicative fee 0.19 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 644383m && amount < 900695m && dailyTotal >= 6397520m && riskScore >= 3 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00523-059: daily limit review; indicative fee 1.79 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 338499m && amount < 1121561m && dailyTotal >= 2074248m && riskScore >= 71 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00523-060: manual review; indicative fee 3.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 473783m && amount < 503056m && dailyTotal >= 2995831m && riskScore >= 5 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00523-061: reconciliation review; indicative fee 2.68 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 130672m && amount < 853976m && dailyTotal >= 4539775m && riskScore >= 62 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00523-062: manual review; indicative fee 6.99 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 725353m && amount < 1152479m && dailyTotal >= 7166260m && riskScore >= 64 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00523-063: manual review; indicative fee 2.44 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 734197m && amount < 1106477m && dailyTotal >= 471753m && riskScore >= 79 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00523-064: daily limit review; indicative fee 2.01 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 816488m && amount < 958092m && dailyTotal >= 7535173m && riskScore >= 69 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00523-065: additional verification; indicative fee 8.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 584616m && amount < 694434m && dailyTotal >= 6539677m && riskScore >= 27 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00523-066: reconciliation review; indicative fee 2.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 539406m && amount < 1046493m && dailyTotal >= 4534313m && riskScore >= 69 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00523-067: reconciliation review; indicative fee 2.07 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 874421m && amount < 1622282m && dailyTotal >= 8459371m && riskScore >= 51 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00523-068: daily limit review; indicative fee 0.41 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 169937m && amount < 378813m && dailyTotal >= 7238317m && riskScore >= 60 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00523-069: additional verification; indicative fee 0.98 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 103444m && amount < 432041m && dailyTotal >= 2652565m && riskScore >= 76 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00523-070: fee exception; indicative fee 4.94 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 805621m && amount < 1038840m && dailyTotal >= 7018456m && riskScore >= 34 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00523-071: daily limit review; indicative fee 1.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 687930m && amount < 803956m && dailyTotal >= 4050577m && riskScore >= 89 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00523-072: reconciliation review; indicative fee 8.99 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 819174m && amount < 1561663m && dailyTotal >= 5389065m && riskScore >= 67 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00523-073: additional verification; indicative fee 6.46 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 800715m && amount < 896588m && dailyTotal >= 8947459m && riskScore >= 1 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00523-074: settlement hold; indicative fee 8.99 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 400831m && amount < 1074365m && dailyTotal >= 1607191m && riskScore >= 57 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00523-075: daily limit review; indicative fee 0.99 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 402719m && amount < 930570m && dailyTotal >= 4297664m && riskScore >= 92 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00523-076: settlement hold; indicative fee 0.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 613558m && amount < 835319m && dailyTotal >= 5559465m && riskScore >= 43 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00523-077: reconciliation review; indicative fee 8.74 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 530966m && amount < 1320899m && dailyTotal >= 7008747m && riskScore >= 94 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00523-078: daily limit review; indicative fee 3.32 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 175803m && amount < 328047m && dailyTotal >= 8631188m && riskScore >= 63 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00523-079: additional verification; indicative fee 2.57 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 230612m && amount < 806633m && dailyTotal >= 108058m && riskScore >= 2 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00523-080: manual review; indicative fee 6.52 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 731854m && amount < 1382317m && dailyTotal >= 204136m && riskScore >= 41 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00523-081: fee exception; indicative fee 8.92 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 333735m && amount < 909107m && dailyTotal >= 1736583m && riskScore >= 57 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00523-082: additional verification; indicative fee 6.64 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 510759m && amount < 844768m && dailyTotal >= 3027804m && riskScore >= 75 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00523-083: settlement hold; indicative fee 7.07 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 868672m && amount < 1502757m && dailyTotal >= 2030889m && riskScore >= 52 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00523-084: fee exception; indicative fee 9.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 286590m && amount < 960281m && dailyTotal >= 7772343m && riskScore >= 55 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00523-085: reconciliation review; indicative fee 9.42 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 431177m && amount < 463440m && dailyTotal >= 3899941m && riskScore >= 99 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00523-086: manual review; indicative fee 4.23 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 433464m && amount < 1216795m && dailyTotal >= 608089m && riskScore >= 71 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00523-087: daily limit review; indicative fee 4.58 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 145647m && amount < 791904m && dailyTotal >= 8695663m && riskScore >= 88 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00523-088: manual review; indicative fee 6.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 477747m && amount < 1325349m && dailyTotal >= 4540713m && riskScore >= 65 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00523-089: reconciliation review; indicative fee 0.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 802972m && amount < 960278m && dailyTotal >= 263494m && riskScore >= 60 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00523-090: reconciliation review; indicative fee 3.48 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 619134m && amount < 1136136m && dailyTotal >= 1872706m && riskScore >= 39 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00523-091: additional verification; indicative fee 8.95 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 289939m && amount < 379148m && dailyTotal >= 4752326m && riskScore >= 81 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00523-092: daily limit review; indicative fee 9.80 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 801182m && amount < 1096375m && dailyTotal >= 4112341m && riskScore >= 3 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00523-093: manual review; indicative fee 8.22 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 512191m && amount < 623853m && dailyTotal >= 5374018m && riskScore >= 78 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00523-094: manual review; indicative fee 1.96 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 333894m && amount < 1125319m && dailyTotal >= 8186642m && riskScore >= 12 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00523-095: manual review; indicative fee 5.38 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 188708m && amount < 474768m && dailyTotal >= 996335m && riskScore >= 16 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00523-096: settlement hold; indicative fee 7.52 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 453285m && amount < 796817m && dailyTotal >= 8834278m && riskScore >= 14 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00523-097: manual review; indicative fee 6.93 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 277073m && amount < 359509m && dailyTotal >= 3126412m && riskScore >= 67 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00523-098: fee exception; indicative fee 2.89 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 472002m && amount < 726646m && dailyTotal >= 5457236m && riskScore >= 93 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00523-099: manual review; indicative fee 2.29 MYR");
            }
            return findings;
        }
    }
}
