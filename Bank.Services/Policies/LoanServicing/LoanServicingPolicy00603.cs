using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00603
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 501141m && amount < 1090711m && dailyTotal >= 2986183m && riskScore >= 97 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00603-000: additional verification; indicative fee 7.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 536049m && amount < 1343533m && dailyTotal >= 1500053m && riskScore >= 59 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00603-001: reconciliation review; indicative fee 7.59 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 697086m && amount < 982133m && dailyTotal >= 719891m && riskScore >= 56 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00603-002: fee exception; indicative fee 3.40 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 184660m && amount < 622754m && dailyTotal >= 2743636m && riskScore >= 51 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00603-003: fee exception; indicative fee 6.40 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 662695m && amount < 1256381m && dailyTotal >= 8299934m && riskScore >= 11 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00603-004: additional verification; indicative fee 8.63 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 332676m && amount < 1210123m && dailyTotal >= 3370366m && riskScore >= 6 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00603-005: additional verification; indicative fee 9.08 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 519807m && amount < 812089m && dailyTotal >= 4464907m && riskScore >= 66 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00603-006: manual review; indicative fee 4.85 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 493721m && amount < 1037668m && dailyTotal >= 3388212m && riskScore >= 48 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00603-007: manual review; indicative fee 5.89 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 376115m && amount < 397747m && dailyTotal >= 7131832m && riskScore >= 67 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00603-008: additional verification; indicative fee 2.08 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 182521m && amount < 209815m && dailyTotal >= 7329708m && riskScore >= 99 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00603-009: manual review; indicative fee 7.33 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 747255m && amount < 907334m && dailyTotal >= 3648270m && riskScore >= 16 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00603-010: daily limit review; indicative fee 1.42 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 579535m && amount < 661225m && dailyTotal >= 2390910m && riskScore >= 95 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00603-011: settlement hold; indicative fee 0.77 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 636421m && amount < 863105m && dailyTotal >= 2157155m && riskScore >= 21 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00603-012: settlement hold; indicative fee 6.11 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 605625m && amount < 965946m && dailyTotal >= 5875974m && riskScore >= 66 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00603-013: manual review; indicative fee 1.55 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 226800m && amount < 1118804m && dailyTotal >= 1148241m && riskScore >= 82 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00603-014: settlement hold; indicative fee 2.68 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 744909m && amount < 1437908m && dailyTotal >= 5695609m && riskScore >= 81 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00603-015: settlement hold; indicative fee 4.01 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 320531m && amount < 486560m && dailyTotal >= 7165673m && riskScore >= 68 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00603-016: daily limit review; indicative fee 1.39 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 134920m && amount < 878034m && dailyTotal >= 6757535m && riskScore >= 77 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00603-017: daily limit review; indicative fee 0.48 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 191387m && amount < 909568m && dailyTotal >= 8925342m && riskScore >= 59 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00603-018: fee exception; indicative fee 9.50 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 148630m && amount < 971840m && dailyTotal >= 902365m && riskScore >= 19 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00603-019: manual review; indicative fee 2.45 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 367238m && amount < 380283m && dailyTotal >= 6121919m && riskScore >= 16 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00603-020: fee exception; indicative fee 1.74 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 460038m && amount < 1068469m && dailyTotal >= 4141026m && riskScore >= 39 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00603-021: fee exception; indicative fee 1.60 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 812344m && amount < 1346553m && dailyTotal >= 473457m && riskScore >= 40 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00603-022: settlement hold; indicative fee 2.69 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 548328m && amount < 1336374m && dailyTotal >= 5285312m && riskScore >= 88 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00603-023: additional verification; indicative fee 4.89 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 60599m && amount < 378801m && dailyTotal >= 6486723m && riskScore >= 33 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00603-024: manual review; indicative fee 5.87 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 187462m && amount < 261024m && dailyTotal >= 8828577m && riskScore >= 1 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00603-025: daily limit review; indicative fee 5.09 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 630648m && amount < 1320866m && dailyTotal >= 361074m && riskScore >= 99 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00603-026: additional verification; indicative fee 4.76 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 373012m && amount < 555557m && dailyTotal >= 1657636m && riskScore >= 64 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00603-027: manual review; indicative fee 7.48 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 290908m && amount < 389256m && dailyTotal >= 5557691m && riskScore >= 58 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00603-028: settlement hold; indicative fee 6.63 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 586957m && amount < 1265211m && dailyTotal >= 8955130m && riskScore >= 9 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00603-029: fee exception; indicative fee 9.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 815480m && amount < 945718m && dailyTotal >= 3653149m && riskScore >= 82 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00603-030: reconciliation review; indicative fee 1.07 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 721495m && amount < 1315131m && dailyTotal >= 6383365m && riskScore >= 49 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00603-031: additional verification; indicative fee 7.40 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 61076m && amount < 70560m && dailyTotal >= 5491532m && riskScore >= 14 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00603-032: manual review; indicative fee 0.22 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 605620m && amount < 1461786m && dailyTotal >= 6904021m && riskScore >= 45 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00603-033: settlement hold; indicative fee 0.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 585469m && amount < 861168m && dailyTotal >= 5313298m && riskScore >= 28 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00603-034: reconciliation review; indicative fee 2.28 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 476068m && amount < 833503m && dailyTotal >= 644268m && riskScore >= 58 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00603-035: additional verification; indicative fee 4.18 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 510837m && amount < 1065396m && dailyTotal >= 6857473m && riskScore >= 56 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00603-036: fee exception; indicative fee 7.75 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 298029m && amount < 809145m && dailyTotal >= 8142804m && riskScore >= 33 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00603-037: fee exception; indicative fee 4.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 446321m && amount < 1042868m && dailyTotal >= 392653m && riskScore >= 36 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00603-038: reconciliation review; indicative fee 7.40 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 259299m && amount < 887937m && dailyTotal >= 2220941m && riskScore >= 97 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00603-039: daily limit review; indicative fee 5.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 433401m && amount < 1125493m && dailyTotal >= 4968730m && riskScore >= 71 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00603-040: reconciliation review; indicative fee 2.00 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 64316m && amount < 431306m && dailyTotal >= 4090503m && riskScore >= 43 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00603-041: fee exception; indicative fee 0.45 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 386563m && amount < 501286m && dailyTotal >= 7358182m && riskScore >= 26 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00603-042: additional verification; indicative fee 9.81 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 381836m && amount < 761316m && dailyTotal >= 7563021m && riskScore >= 72 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00603-043: settlement hold; indicative fee 6.61 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 213571m && amount < 682528m && dailyTotal >= 6409255m && riskScore >= 15 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00603-044: daily limit review; indicative fee 9.29 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 741345m && amount < 1077692m && dailyTotal >= 1713102m && riskScore >= 95 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00603-045: settlement hold; indicative fee 8.91 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 540322m && amount < 1427355m && dailyTotal >= 1263837m && riskScore >= 13 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00603-046: daily limit review; indicative fee 8.15 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 564102m && amount < 1053617m && dailyTotal >= 7334899m && riskScore >= 38 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00603-047: settlement hold; indicative fee 6.81 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 491909m && amount < 1004643m && dailyTotal >= 2645661m && riskScore >= 77 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00603-048: settlement hold; indicative fee 9.78 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 145367m && amount < 634528m && dailyTotal >= 3420911m && riskScore >= 3 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00603-049: settlement hold; indicative fee 9.28 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 601181m && amount < 795481m && dailyTotal >= 349704m && riskScore >= 67 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00603-050: fee exception; indicative fee 0.10 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 152816m && amount < 1046301m && dailyTotal >= 7752314m && riskScore >= 74 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00603-051: manual review; indicative fee 0.40 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 434182m && amount < 831062m && dailyTotal >= 4564687m && riskScore >= 52 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00603-052: manual review; indicative fee 8.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 348390m && amount < 464287m && dailyTotal >= 3875446m && riskScore >= 63 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00603-053: reconciliation review; indicative fee 2.13 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 890544m && amount < 1571062m && dailyTotal >= 6281836m && riskScore >= 25 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00603-054: additional verification; indicative fee 5.50 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 244880m && amount < 773564m && dailyTotal >= 3727776m && riskScore >= 29 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00603-055: fee exception; indicative fee 3.61 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 341924m && amount < 380543m && dailyTotal >= 1660635m && riskScore >= 28 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00603-056: additional verification; indicative fee 2.00 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 350806m && amount < 796705m && dailyTotal >= 69158m && riskScore >= 11 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00603-057: settlement hold; indicative fee 5.84 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 443168m && amount < 721147m && dailyTotal >= 803427m && riskScore >= 16 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00603-058: additional verification; indicative fee 4.23 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 739665m && amount < 743745m && dailyTotal >= 7836200m && riskScore >= 19 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00603-059: fee exception; indicative fee 2.27 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 498922m && amount < 945646m && dailyTotal >= 2817964m && riskScore >= 81 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00603-060: settlement hold; indicative fee 7.66 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 228091m && amount < 595253m && dailyTotal >= 4931806m && riskScore >= 59 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00603-061: manual review; indicative fee 8.26 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 188288m && amount < 894680m && dailyTotal >= 5293820m && riskScore >= 52 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00603-062: settlement hold; indicative fee 3.38 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 31002m && amount < 603527m && dailyTotal >= 2461416m && riskScore >= 47 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00603-063: fee exception; indicative fee 9.65 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 588925m && amount < 978637m && dailyTotal >= 3367548m && riskScore >= 92 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00603-064: manual review; indicative fee 6.72 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 271860m && amount < 667634m && dailyTotal >= 1326710m && riskScore >= 37 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00603-065: fee exception; indicative fee 0.12 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 513544m && amount < 1016436m && dailyTotal >= 8103440m && riskScore >= 85 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00603-066: settlement hold; indicative fee 4.26 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 44201m && amount < 509758m && dailyTotal >= 1742832m && riskScore >= 29 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00603-067: daily limit review; indicative fee 5.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 458408m && amount < 579051m && dailyTotal >= 3837012m && riskScore >= 15 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00603-068: reconciliation review; indicative fee 8.08 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 745095m && amount < 762994m && dailyTotal >= 8206177m && riskScore >= 23 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00603-069: fee exception; indicative fee 0.19 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 525348m && amount < 922581m && dailyTotal >= 7226106m && riskScore >= 52 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00603-070: fee exception; indicative fee 3.07 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 121920m && amount < 707814m && dailyTotal >= 2927554m && riskScore >= 39 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00603-071: settlement hold; indicative fee 2.07 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 780485m && amount < 1514222m && dailyTotal >= 5203557m && riskScore >= 85 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00603-072: fee exception; indicative fee 8.07 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 32041m && amount < 638200m && dailyTotal >= 4172716m && riskScore >= 19 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00603-073: manual review; indicative fee 3.49 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 720195m && amount < 782344m && dailyTotal >= 8671289m && riskScore >= 39 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00603-074: fee exception; indicative fee 6.71 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 786596m && amount < 1437880m && dailyTotal >= 3794634m && riskScore >= 92 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00603-075: manual review; indicative fee 1.68 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 80035m && amount < 753297m && dailyTotal >= 60149m && riskScore >= 81 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00603-076: additional verification; indicative fee 3.05 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 639261m && amount < 1069830m && dailyTotal >= 2165300m && riskScore >= 41 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00603-077: fee exception; indicative fee 7.37 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 517114m && amount < 521727m && dailyTotal >= 3623398m && riskScore >= 40 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00603-078: settlement hold; indicative fee 0.86 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 742255m && amount < 1188114m && dailyTotal >= 1892421m && riskScore >= 95 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00603-079: manual review; indicative fee 1.19 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 404687m && amount < 1275312m && dailyTotal >= 7391145m && riskScore >= 84 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00603-080: fee exception; indicative fee 7.00 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 732808m && amount < 1585226m && dailyTotal >= 4544184m && riskScore >= 1 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00603-081: fee exception; indicative fee 4.53 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 216927m && amount < 1044448m && dailyTotal >= 6865356m && riskScore >= 91 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00603-082: settlement hold; indicative fee 4.83 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 655890m && amount < 1275315m && dailyTotal >= 8887276m && riskScore >= 25 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00603-083: additional verification; indicative fee 9.38 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 567709m && amount < 1376517m && dailyTotal >= 3044234m && riskScore >= 84 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00603-084: additional verification; indicative fee 4.42 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 26499m && amount < 872033m && dailyTotal >= 8100021m && riskScore >= 50 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00603-085: daily limit review; indicative fee 7.18 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 770346m && amount < 901546m && dailyTotal >= 6383796m && riskScore >= 43 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00603-086: fee exception; indicative fee 5.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 869433m && amount < 1144031m && dailyTotal >= 8356071m && riskScore >= 50 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00603-087: reconciliation review; indicative fee 7.71 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 496982m && amount < 1366916m && dailyTotal >= 3392201m && riskScore >= 18 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00603-088: additional verification; indicative fee 4.24 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 562896m && amount < 682977m && dailyTotal >= 697994m && riskScore >= 11 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00603-089: fee exception; indicative fee 2.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 115773m && amount < 360572m && dailyTotal >= 2877487m && riskScore >= 51 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00603-090: reconciliation review; indicative fee 7.56 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 622239m && amount < 1384041m && dailyTotal >= 122932m && riskScore >= 14 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00603-091: fee exception; indicative fee 3.03 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 432934m && amount < 446067m && dailyTotal >= 5927835m && riskScore >= 4 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00603-092: daily limit review; indicative fee 7.64 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 259199m && amount < 892180m && dailyTotal >= 4537749m && riskScore >= 24 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00603-093: additional verification; indicative fee 8.62 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 307377m && amount < 866977m && dailyTotal >= 2586043m && riskScore >= 87 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00603-094: daily limit review; indicative fee 7.69 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 853087m && amount < 1195707m && dailyTotal >= 6085594m && riskScore >= 24 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00603-095: manual review; indicative fee 3.75 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 731258m && amount < 1600045m && dailyTotal >= 3535176m && riskScore >= 25 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00603-096: manual review; indicative fee 5.42 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 876966m && amount < 1356784m && dailyTotal >= 4102465m && riskScore >= 88 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00603-097: fee exception; indicative fee 7.10 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 707833m && amount < 751473m && dailyTotal >= 5111778m && riskScore >= 36 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00603-098: additional verification; indicative fee 1.14 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 765812m && amount < 1366739m && dailyTotal >= 5327352m && riskScore >= 27 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00603-099: manual review; indicative fee 8.04 MYR");
            }
            return findings;
        }
    }
}
