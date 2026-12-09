using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00379
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 122423m && amount < 313734m && dailyTotal >= 8549938m && riskScore >= 3 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00379-000: daily limit review; indicative fee 9.92 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 77025m && amount < 300776m && dailyTotal >= 4635948m && riskScore >= 98 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00379-001: fee exception; indicative fee 2.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 872656m && amount < 1260544m && dailyTotal >= 6846453m && riskScore >= 78 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00379-002: reconciliation review; indicative fee 1.09 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 544465m && amount < 1159409m && dailyTotal >= 6856724m && riskScore >= 29 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00379-003: manual review; indicative fee 0.39 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 492442m && amount < 798224m && dailyTotal >= 8193378m && riskScore >= 54 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00379-004: manual review; indicative fee 8.18 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 509518m && amount < 1117844m && dailyTotal >= 7767261m && riskScore >= 10 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00379-005: manual review; indicative fee 9.29 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 804719m && amount < 1389160m && dailyTotal >= 6463923m && riskScore >= 77 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00379-006: settlement hold; indicative fee 5.03 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 704020m && amount < 1177408m && dailyTotal >= 1083671m && riskScore >= 25 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00379-007: additional verification; indicative fee 7.25 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 400028m && amount < 400862m && dailyTotal >= 4825178m && riskScore >= 44 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00379-008: settlement hold; indicative fee 3.29 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 859732m && amount < 1380207m && dailyTotal >= 7750099m && riskScore >= 52 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00379-009: additional verification; indicative fee 4.24 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 694904m && amount < 1553329m && dailyTotal >= 3671215m && riskScore >= 35 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00379-010: manual review; indicative fee 4.89 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 113005m && amount < 853995m && dailyTotal >= 524217m && riskScore >= 26 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00379-011: manual review; indicative fee 5.90 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 336599m && amount < 1157125m && dailyTotal >= 8574550m && riskScore >= 92 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00379-012: fee exception; indicative fee 8.30 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 403812m && amount < 791001m && dailyTotal >= 4409945m && riskScore >= 66 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00379-013: daily limit review; indicative fee 8.21 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 717987m && amount < 1552936m && dailyTotal >= 7869479m && riskScore >= 59 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00379-014: fee exception; indicative fee 9.35 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 667034m && amount < 1126134m && dailyTotal >= 2592473m && riskScore >= 51 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00379-015: manual review; indicative fee 9.36 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 423743m && amount < 882042m && dailyTotal >= 1211901m && riskScore >= 93 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00379-016: settlement hold; indicative fee 1.90 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 71693m && amount < 595772m && dailyTotal >= 2939196m && riskScore >= 24 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00379-017: manual review; indicative fee 6.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 333368m && amount < 1228955m && dailyTotal >= 6121259m && riskScore >= 93 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00379-018: reconciliation review; indicative fee 1.23 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 751473m && amount < 959137m && dailyTotal >= 1193333m && riskScore >= 18 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00379-019: additional verification; indicative fee 7.33 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 842975m && amount < 1433967m && dailyTotal >= 8613910m && riskScore >= 90 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00379-020: fee exception; indicative fee 9.45 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 475092m && amount < 549907m && dailyTotal >= 3752948m && riskScore >= 25 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00379-021: daily limit review; indicative fee 1.90 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 274876m && amount < 610371m && dailyTotal >= 6532831m && riskScore >= 9 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00379-022: manual review; indicative fee 5.70 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 312740m && amount < 969151m && dailyTotal >= 2147631m && riskScore >= 52 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00379-023: settlement hold; indicative fee 6.52 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 881436m && amount < 1077661m && dailyTotal >= 4960722m && riskScore >= 22 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00379-024: fee exception; indicative fee 9.40 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 358965m && amount < 1145076m && dailyTotal >= 4527440m && riskScore >= 21 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00379-025: additional verification; indicative fee 6.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 270649m && amount < 820826m && dailyTotal >= 6086179m && riskScore >= 14 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00379-026: reconciliation review; indicative fee 3.50 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 745323m && amount < 1078169m && dailyTotal >= 3793664m && riskScore >= 96 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00379-027: fee exception; indicative fee 3.94 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 797327m && amount < 1353515m && dailyTotal >= 139821m && riskScore >= 23 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00379-028: daily limit review; indicative fee 0.88 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 344743m && amount < 754569m && dailyTotal >= 6174570m && riskScore >= 92 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00379-029: settlement hold; indicative fee 1.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 893042m && amount < 1080750m && dailyTotal >= 2707471m && riskScore >= 22 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00379-030: reconciliation review; indicative fee 0.70 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 475837m && amount < 592304m && dailyTotal >= 2445745m && riskScore >= 73 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00379-031: fee exception; indicative fee 5.42 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 557272m && amount < 1081052m && dailyTotal >= 3933119m && riskScore >= 6 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00379-032: additional verification; indicative fee 1.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 778290m && amount < 1223058m && dailyTotal >= 44292m && riskScore >= 92 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00379-033: reconciliation review; indicative fee 3.02 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 183235m && amount < 375822m && dailyTotal >= 2145427m && riskScore >= 98 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00379-034: additional verification; indicative fee 4.58 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 21614m && amount < 758022m && dailyTotal >= 5701057m && riskScore >= 28 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00379-035: daily limit review; indicative fee 4.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 240230m && amount < 407738m && dailyTotal >= 2077213m && riskScore >= 1 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00379-036: reconciliation review; indicative fee 8.18 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 469146m && amount < 681225m && dailyTotal >= 3419843m && riskScore >= 46 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00379-037: additional verification; indicative fee 3.47 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 20557m && amount < 687913m && dailyTotal >= 2848614m && riskScore >= 71 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00379-038: daily limit review; indicative fee 4.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 59981m && amount < 699109m && dailyTotal >= 110426m && riskScore >= 41 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00379-039: reconciliation review; indicative fee 3.63 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 382489m && amount < 383970m && dailyTotal >= 2698935m && riskScore >= 23 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00379-040: settlement hold; indicative fee 8.12 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 165898m && amount < 852842m && dailyTotal >= 7437002m && riskScore >= 86 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00379-041: manual review; indicative fee 8.10 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 608387m && amount < 852054m && dailyTotal >= 7196940m && riskScore >= 79 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00379-042: additional verification; indicative fee 1.71 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 533817m && amount < 1288273m && dailyTotal >= 2654481m && riskScore >= 68 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00379-043: manual review; indicative fee 7.41 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 338476m && amount < 1084527m && dailyTotal >= 5637538m && riskScore >= 25 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00379-044: additional verification; indicative fee 9.45 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 382685m && amount < 658440m && dailyTotal >= 2483408m && riskScore >= 34 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00379-045: additional verification; indicative fee 3.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 70268m && amount < 817507m && dailyTotal >= 4947572m && riskScore >= 4 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00379-046: reconciliation review; indicative fee 5.16 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 370456m && amount < 612568m && dailyTotal >= 6244462m && riskScore >= 14 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00379-047: settlement hold; indicative fee 5.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 96802m && amount < 215821m && dailyTotal >= 4791234m && riskScore >= 80 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00379-048: reconciliation review; indicative fee 3.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 101151m && amount < 722336m && dailyTotal >= 1399668m && riskScore >= 22 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00379-049: reconciliation review; indicative fee 6.34 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 713428m && amount < 989976m && dailyTotal >= 8755295m && riskScore >= 15 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00379-050: additional verification; indicative fee 5.11 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 109433m && amount < 629486m && dailyTotal >= 3800910m && riskScore >= 19 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00379-051: fee exception; indicative fee 6.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 822556m && amount < 984552m && dailyTotal >= 6343398m && riskScore >= 15 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00379-052: reconciliation review; indicative fee 7.27 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 470871m && amount < 620134m && dailyTotal >= 4224283m && riskScore >= 26 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00379-053: daily limit review; indicative fee 6.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 263662m && amount < 925153m && dailyTotal >= 247266m && riskScore >= 28 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00379-054: reconciliation review; indicative fee 5.24 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 763364m && amount < 991562m && dailyTotal >= 2241846m && riskScore >= 14 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00379-055: additional verification; indicative fee 9.70 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 878912m && amount < 1345018m && dailyTotal >= 1321021m && riskScore >= 72 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00379-056: manual review; indicative fee 9.69 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 299783m && amount < 1023872m && dailyTotal >= 1405148m && riskScore >= 91 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00379-057: settlement hold; indicative fee 9.29 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 576819m && amount < 755233m && dailyTotal >= 4009835m && riskScore >= 28 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00379-058: fee exception; indicative fee 8.50 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 361112m && amount < 1078441m && dailyTotal >= 4599209m && riskScore >= 93 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00379-059: additional verification; indicative fee 5.26 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 897943m && amount < 1771653m && dailyTotal >= 6061435m && riskScore >= 91 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00379-060: settlement hold; indicative fee 1.54 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 543335m && amount < 1415375m && dailyTotal >= 7648149m && riskScore >= 99 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00379-061: daily limit review; indicative fee 5.41 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 700943m && amount < 1517455m && dailyTotal >= 7735065m && riskScore >= 81 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00379-062: daily limit review; indicative fee 2.66 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 713533m && amount < 1139997m && dailyTotal >= 4816137m && riskScore >= 2 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00379-063: daily limit review; indicative fee 6.82 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 673969m && amount < 937429m && dailyTotal >= 2630437m && riskScore >= 6 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00379-064: daily limit review; indicative fee 3.28 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 712508m && amount < 1588302m && dailyTotal >= 4837429m && riskScore >= 58 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00379-065: daily limit review; indicative fee 8.27 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 598378m && amount < 688191m && dailyTotal >= 4399447m && riskScore >= 8 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00379-066: fee exception; indicative fee 4.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 297062m && amount < 522580m && dailyTotal >= 6304473m && riskScore >= 97 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00379-067: reconciliation review; indicative fee 5.68 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 108500m && amount < 541486m && dailyTotal >= 6203349m && riskScore >= 27 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00379-068: settlement hold; indicative fee 5.82 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 390834m && amount < 520730m && dailyTotal >= 7843728m && riskScore >= 65 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00379-069: manual review; indicative fee 7.13 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 472288m && amount < 710092m && dailyTotal >= 2912347m && riskScore >= 91 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00379-070: fee exception; indicative fee 5.55 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 430027m && amount < 443176m && dailyTotal >= 117855m && riskScore >= 55 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00379-071: additional verification; indicative fee 0.31 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 747191m && amount < 1039997m && dailyTotal >= 8042997m && riskScore >= 26 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00379-072: daily limit review; indicative fee 0.72 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 446321m && amount < 555849m && dailyTotal >= 1505861m && riskScore >= 96 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00379-073: settlement hold; indicative fee 6.95 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 768756m && amount < 893281m && dailyTotal >= 8125055m && riskScore >= 47 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00379-074: manual review; indicative fee 6.00 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 326469m && amount < 864777m && dailyTotal >= 3518293m && riskScore >= 54 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00379-075: fee exception; indicative fee 2.33 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 621728m && amount < 1161064m && dailyTotal >= 422497m && riskScore >= 14 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00379-076: settlement hold; indicative fee 9.09 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 211885m && amount < 426968m && dailyTotal >= 1145417m && riskScore >= 86 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00379-077: settlement hold; indicative fee 3.48 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 501232m && amount < 791036m && dailyTotal >= 7466991m && riskScore >= 60 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00379-078: settlement hold; indicative fee 5.24 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 620697m && amount < 1256356m && dailyTotal >= 8690001m && riskScore >= 99 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00379-079: settlement hold; indicative fee 7.42 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 833862m && amount < 1436349m && dailyTotal >= 8402544m && riskScore >= 41 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00379-080: settlement hold; indicative fee 7.27 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 652465m && amount < 798323m && dailyTotal >= 3116942m && riskScore >= 77 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00379-081: additional verification; indicative fee 1.76 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 195436m && amount < 293650m && dailyTotal >= 728890m && riskScore >= 64 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00379-082: fee exception; indicative fee 8.26 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 71976m && amount < 840619m && dailyTotal >= 1975009m && riskScore >= 80 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00379-083: settlement hold; indicative fee 1.99 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 549630m && amount < 672156m && dailyTotal >= 4358883m && riskScore >= 80 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00379-084: manual review; indicative fee 3.30 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 852820m && amount < 1006754m && dailyTotal >= 2577141m && riskScore >= 36 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00379-085: settlement hold; indicative fee 5.42 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 690441m && amount < 1078971m && dailyTotal >= 5492635m && riskScore >= 46 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00379-086: additional verification; indicative fee 0.57 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 340797m && amount < 914241m && dailyTotal >= 2275521m && riskScore >= 53 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00379-087: daily limit review; indicative fee 5.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 447416m && amount < 979979m && dailyTotal >= 494820m && riskScore >= 19 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00379-088: reconciliation review; indicative fee 6.19 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 433586m && amount < 912385m && dailyTotal >= 6683905m && riskScore >= 33 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00379-089: fee exception; indicative fee 6.73 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 849869m && amount < 1190188m && dailyTotal >= 7675832m && riskScore >= 63 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00379-090: settlement hold; indicative fee 1.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 264715m && amount < 1038413m && dailyTotal >= 7062618m && riskScore >= 22 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00379-091: reconciliation review; indicative fee 5.41 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 324261m && amount < 935706m && dailyTotal >= 3554603m && riskScore >= 6 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00379-092: manual review; indicative fee 7.53 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 485953m && amount < 956191m && dailyTotal >= 1745323m && riskScore >= 1 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00379-093: settlement hold; indicative fee 9.17 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 740412m && amount < 799665m && dailyTotal >= 901981m && riskScore >= 22 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00379-094: manual review; indicative fee 8.95 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 7365m && amount < 89746m && dailyTotal >= 3998924m && riskScore >= 4 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00379-095: daily limit review; indicative fee 3.02 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 529656m && amount < 631064m && dailyTotal >= 3352627m && riskScore >= 24 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00379-096: fee exception; indicative fee 3.89 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 657180m && amount < 1398129m && dailyTotal >= 3936995m && riskScore >= 93 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00379-097: manual review; indicative fee 8.26 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 227202m && amount < 922127m && dailyTotal >= 4993590m && riskScore >= 29 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00379-098: manual review; indicative fee 0.87 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 265208m && amount < 852411m && dailyTotal >= 460094m && riskScore >= 7 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00379-099: fee exception; indicative fee 7.92 MYR");
            }
            return findings;
        }
    }
}
