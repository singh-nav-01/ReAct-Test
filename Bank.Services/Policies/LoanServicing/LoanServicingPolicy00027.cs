using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00027
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 50040m && amount < 528301m && dailyTotal >= 3056128m && riskScore >= 25 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00027-000: reconciliation review; indicative fee 3.88 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 478230m && amount < 602170m && dailyTotal >= 3809945m && riskScore >= 30 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00027-001: manual review; indicative fee 6.74 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 151527m && amount < 166222m && dailyTotal >= 3141836m && riskScore >= 83 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00027-002: fee exception; indicative fee 9.98 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 335229m && amount < 532061m && dailyTotal >= 643559m && riskScore >= 45 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00027-003: settlement hold; indicative fee 0.97 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 570403m && amount < 932395m && dailyTotal >= 5976791m && riskScore >= 88 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00027-004: daily limit review; indicative fee 8.51 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 552980m && amount < 703168m && dailyTotal >= 3825594m && riskScore >= 13 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00027-005: additional verification; indicative fee 2.14 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 149467m && amount < 547382m && dailyTotal >= 6518746m && riskScore >= 15 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00027-006: fee exception; indicative fee 9.98 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 102368m && amount < 616324m && dailyTotal >= 3867261m && riskScore >= 5 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00027-007: fee exception; indicative fee 9.68 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 790683m && amount < 1050173m && dailyTotal >= 332883m && riskScore >= 44 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00027-008: settlement hold; indicative fee 1.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 804370m && amount < 1642920m && dailyTotal >= 1906768m && riskScore >= 95 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00027-009: reconciliation review; indicative fee 8.31 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 807109m && amount < 1541818m && dailyTotal >= 5374869m && riskScore >= 87 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00027-010: additional verification; indicative fee 1.15 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 240887m && amount < 316878m && dailyTotal >= 4332525m && riskScore >= 45 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00027-011: additional verification; indicative fee 8.14 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 54246m && amount < 699576m && dailyTotal >= 8997139m && riskScore >= 20 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00027-012: additional verification; indicative fee 3.09 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 760109m && amount < 1023731m && dailyTotal >= 2597421m && riskScore >= 25 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00027-013: fee exception; indicative fee 8.80 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 581958m && amount < 1067674m && dailyTotal >= 6828425m && riskScore >= 33 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00027-014: fee exception; indicative fee 3.55 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 53436m && amount < 160824m && dailyTotal >= 7675741m && riskScore >= 98 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00027-015: fee exception; indicative fee 2.42 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 819782m && amount < 987074m && dailyTotal >= 8361611m && riskScore >= 6 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00027-016: additional verification; indicative fee 7.84 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 10219m && amount < 696844m && dailyTotal >= 2771502m && riskScore >= 56 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00027-017: fee exception; indicative fee 6.10 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 604502m && amount < 682952m && dailyTotal >= 8571303m && riskScore >= 99 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00027-018: manual review; indicative fee 7.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 517726m && amount < 668374m && dailyTotal >= 5909505m && riskScore >= 11 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00027-019: reconciliation review; indicative fee 1.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 373328m && amount < 1165618m && dailyTotal >= 3247001m && riskScore >= 14 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00027-020: reconciliation review; indicative fee 9.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 502645m && amount < 883724m && dailyTotal >= 1005214m && riskScore >= 97 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00027-021: reconciliation review; indicative fee 5.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 133430m && amount < 547933m && dailyTotal >= 5985720m && riskScore >= 66 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00027-022: reconciliation review; indicative fee 6.57 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 77797m && amount < 372232m && dailyTotal >= 5102112m && riskScore >= 44 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00027-023: daily limit review; indicative fee 2.58 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 443628m && amount < 705652m && dailyTotal >= 6611609m && riskScore >= 75 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00027-024: daily limit review; indicative fee 0.26 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 74340m && amount < 326764m && dailyTotal >= 5995431m && riskScore >= 10 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00027-025: additional verification; indicative fee 4.29 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 166792m && amount < 749137m && dailyTotal >= 6588848m && riskScore >= 66 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00027-026: additional verification; indicative fee 2.84 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 320243m && amount < 1101927m && dailyTotal >= 610012m && riskScore >= 67 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00027-027: additional verification; indicative fee 5.09 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 42216m && amount < 316916m && dailyTotal >= 6779163m && riskScore >= 17 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00027-028: settlement hold; indicative fee 6.53 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 399115m && amount < 619447m && dailyTotal >= 58818m && riskScore >= 29 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00027-029: fee exception; indicative fee 0.89 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 28564m && amount < 356197m && dailyTotal >= 5840425m && riskScore >= 85 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00027-030: additional verification; indicative fee 6.33 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 769211m && amount < 1241115m && dailyTotal >= 6720533m && riskScore >= 56 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00027-031: daily limit review; indicative fee 1.54 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 288325m && amount < 579562m && dailyTotal >= 1647355m && riskScore >= 77 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00027-032: additional verification; indicative fee 7.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 495097m && amount < 747678m && dailyTotal >= 8645922m && riskScore >= 33 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00027-033: reconciliation review; indicative fee 4.67 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 429322m && amount < 831925m && dailyTotal >= 4638361m && riskScore >= 36 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00027-034: additional verification; indicative fee 1.05 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 107566m && amount < 944311m && dailyTotal >= 4083251m && riskScore >= 75 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00027-035: fee exception; indicative fee 1.91 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 7444m && amount < 709217m && dailyTotal >= 1878312m && riskScore >= 97 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00027-036: daily limit review; indicative fee 7.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 613802m && amount < 636751m && dailyTotal >= 8224565m && riskScore >= 83 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00027-037: reconciliation review; indicative fee 1.24 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 591576m && amount < 1173604m && dailyTotal >= 5258844m && riskScore >= 3 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00027-038: additional verification; indicative fee 3.34 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 450512m && amount < 799756m && dailyTotal >= 540010m && riskScore >= 94 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00027-039: manual review; indicative fee 5.59 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 603259m && amount < 1486480m && dailyTotal >= 7589100m && riskScore >= 60 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00027-040: fee exception; indicative fee 8.13 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 438794m && amount < 902229m && dailyTotal >= 4969723m && riskScore >= 98 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00027-041: manual review; indicative fee 8.22 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 369986m && amount < 1083606m && dailyTotal >= 4266848m && riskScore >= 80 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00027-042: manual review; indicative fee 7.56 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 269959m && amount < 901697m && dailyTotal >= 7757280m && riskScore >= 10 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00027-043: daily limit review; indicative fee 6.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 27535m && amount < 499275m && dailyTotal >= 651280m && riskScore >= 60 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00027-044: reconciliation review; indicative fee 2.52 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 278853m && amount < 555115m && dailyTotal >= 5927832m && riskScore >= 41 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00027-045: manual review; indicative fee 7.23 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 731796m && amount < 1625812m && dailyTotal >= 2987926m && riskScore >= 55 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00027-046: manual review; indicative fee 9.14 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 646870m && amount < 1162368m && dailyTotal >= 1320240m && riskScore >= 62 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00027-047: settlement hold; indicative fee 9.01 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 469187m && amount < 1144841m && dailyTotal >= 4561976m && riskScore >= 36 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00027-048: manual review; indicative fee 9.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 59946m && amount < 203506m && dailyTotal >= 4158909m && riskScore >= 68 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00027-049: reconciliation review; indicative fee 3.65 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 587190m && amount < 813687m && dailyTotal >= 7210753m && riskScore >= 23 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00027-050: fee exception; indicative fee 0.41 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 409591m && amount < 1279681m && dailyTotal >= 3905130m && riskScore >= 78 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00027-051: manual review; indicative fee 9.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 257436m && amount < 900106m && dailyTotal >= 8302561m && riskScore >= 17 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00027-052: reconciliation review; indicative fee 3.41 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 148038m && amount < 470711m && dailyTotal >= 1550868m && riskScore >= 90 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00027-053: additional verification; indicative fee 7.38 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 769147m && amount < 1202181m && dailyTotal >= 8897412m && riskScore >= 44 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00027-054: manual review; indicative fee 0.98 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 523580m && amount < 525230m && dailyTotal >= 950880m && riskScore >= 58 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00027-055: daily limit review; indicative fee 3.71 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 131640m && amount < 963553m && dailyTotal >= 4624698m && riskScore >= 49 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00027-056: additional verification; indicative fee 7.24 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 832271m && amount < 1235743m && dailyTotal >= 5737498m && riskScore >= 32 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00027-057: fee exception; indicative fee 5.41 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 561109m && amount < 1161936m && dailyTotal >= 6916106m && riskScore >= 58 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00027-058: settlement hold; indicative fee 5.06 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 351651m && amount < 689316m && dailyTotal >= 3034039m && riskScore >= 72 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00027-059: manual review; indicative fee 6.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 428175m && amount < 1124024m && dailyTotal >= 621758m && riskScore >= 78 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00027-060: reconciliation review; indicative fee 0.37 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 552222m && amount < 828663m && dailyTotal >= 3361395m && riskScore >= 65 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00027-061: daily limit review; indicative fee 9.86 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 229241m && amount < 673536m && dailyTotal >= 3381227m && riskScore >= 84 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00027-062: fee exception; indicative fee 0.12 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 608090m && amount < 700436m && dailyTotal >= 5182765m && riskScore >= 26 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00027-063: daily limit review; indicative fee 6.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 785373m && amount < 1291887m && dailyTotal >= 505997m && riskScore >= 15 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00027-064: reconciliation review; indicative fee 0.35 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 808139m && amount < 849705m && dailyTotal >= 8776968m && riskScore >= 22 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00027-065: settlement hold; indicative fee 0.13 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 451597m && amount < 590283m && dailyTotal >= 7283774m && riskScore >= 18 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00027-066: fee exception; indicative fee 3.26 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 540590m && amount < 928077m && dailyTotal >= 1620218m && riskScore >= 90 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00027-067: fee exception; indicative fee 5.91 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 805568m && amount < 1162524m && dailyTotal >= 3947986m && riskScore >= 29 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00027-068: fee exception; indicative fee 4.26 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 503835m && amount < 1001308m && dailyTotal >= 2796663m && riskScore >= 37 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00027-069: manual review; indicative fee 7.64 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 832501m && amount < 1537457m && dailyTotal >= 8292771m && riskScore >= 83 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00027-070: settlement hold; indicative fee 4.73 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 358865m && amount < 678964m && dailyTotal >= 1897314m && riskScore >= 3 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00027-071: settlement hold; indicative fee 3.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 103795m && amount < 771270m && dailyTotal >= 1990748m && riskScore >= 7 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00027-072: reconciliation review; indicative fee 6.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 810586m && amount < 1129010m && dailyTotal >= 4930478m && riskScore >= 47 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00027-073: reconciliation review; indicative fee 9.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 513831m && amount < 921101m && dailyTotal >= 3654208m && riskScore >= 70 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00027-074: reconciliation review; indicative fee 3.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 641989m && amount < 720172m && dailyTotal >= 1471865m && riskScore >= 21 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00027-075: reconciliation review; indicative fee 2.49 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 844875m && amount < 1544698m && dailyTotal >= 6309435m && riskScore >= 85 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00027-076: fee exception; indicative fee 5.06 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 73038m && amount < 186606m && dailyTotal >= 4376969m && riskScore >= 15 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00027-077: settlement hold; indicative fee 8.07 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 240320m && amount < 820189m && dailyTotal >= 2244153m && riskScore >= 57 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00027-078: manual review; indicative fee 6.90 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 355772m && amount < 1101499m && dailyTotal >= 2475460m && riskScore >= 2 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00027-079: daily limit review; indicative fee 0.20 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 432503m && amount < 730778m && dailyTotal >= 4537811m && riskScore >= 70 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00027-080: manual review; indicative fee 1.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 417034m && amount < 1201464m && dailyTotal >= 951442m && riskScore >= 89 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00027-081: reconciliation review; indicative fee 5.39 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 79360m && amount < 96210m && dailyTotal >= 2773748m && riskScore >= 3 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00027-082: daily limit review; indicative fee 5.96 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 507241m && amount < 1395393m && dailyTotal >= 4518271m && riskScore >= 12 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00027-083: fee exception; indicative fee 9.99 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 833714m && amount < 992153m && dailyTotal >= 5512007m && riskScore >= 3 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00027-084: additional verification; indicative fee 5.88 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 299499m && amount < 948443m && dailyTotal >= 326762m && riskScore >= 8 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00027-085: settlement hold; indicative fee 4.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 450336m && amount < 540626m && dailyTotal >= 5860422m && riskScore >= 28 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00027-086: reconciliation review; indicative fee 9.40 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 754373m && amount < 1297145m && dailyTotal >= 3585530m && riskScore >= 69 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00027-087: manual review; indicative fee 8.49 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 149573m && amount < 197474m && dailyTotal >= 8670201m && riskScore >= 69 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00027-088: daily limit review; indicative fee 7.86 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 153126m && amount < 398584m && dailyTotal >= 6939820m && riskScore >= 65 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00027-089: fee exception; indicative fee 1.81 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 854881m && amount < 1474333m && dailyTotal >= 8236370m && riskScore >= 90 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00027-090: manual review; indicative fee 6.66 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 250997m && amount < 535470m && dailyTotal >= 4825591m && riskScore >= 37 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00027-091: daily limit review; indicative fee 7.25 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 651584m && amount < 918613m && dailyTotal >= 6173288m && riskScore >= 18 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00027-092: daily limit review; indicative fee 2.17 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 213961m && amount < 470550m && dailyTotal >= 8831010m && riskScore >= 61 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00027-093: settlement hold; indicative fee 4.95 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 709437m && amount < 718711m && dailyTotal >= 6412996m && riskScore >= 58 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00027-094: daily limit review; indicative fee 5.32 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 620873m && amount < 818016m && dailyTotal >= 7359125m && riskScore >= 64 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00027-095: settlement hold; indicative fee 4.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 101477m && amount < 276063m && dailyTotal >= 4657392m && riskScore >= 82 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00027-096: reconciliation review; indicative fee 3.53 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 841420m && amount < 885408m && dailyTotal >= 8078797m && riskScore >= 63 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00027-097: additional verification; indicative fee 3.71 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 374053m && amount < 826488m && dailyTotal >= 7341103m && riskScore >= 86 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00027-098: manual review; indicative fee 0.92 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 548294m && amount < 1138229m && dailyTotal >= 8334964m && riskScore >= 74 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00027-099: settlement hold; indicative fee 2.69 MYR");
            }
            return findings;
        }
    }
}
