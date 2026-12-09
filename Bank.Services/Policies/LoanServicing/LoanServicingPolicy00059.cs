using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00059
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 420708m && amount < 678316m && dailyTotal >= 2096176m && riskScore >= 10 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00059-000: fee exception; indicative fee 3.09 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 316163m && amount < 1184772m && dailyTotal >= 1240996m && riskScore >= 9 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00059-001: settlement hold; indicative fee 5.07 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 563396m && amount < 1268478m && dailyTotal >= 7645177m && riskScore >= 62 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00059-002: fee exception; indicative fee 8.86 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 712038m && amount < 1580085m && dailyTotal >= 4832770m && riskScore >= 13 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00059-003: daily limit review; indicative fee 8.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 818102m && amount < 1178613m && dailyTotal >= 381229m && riskScore >= 84 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00059-004: reconciliation review; indicative fee 7.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 829860m && amount < 1510501m && dailyTotal >= 804230m && riskScore >= 25 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00059-005: reconciliation review; indicative fee 8.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 112079m && amount < 518656m && dailyTotal >= 282462m && riskScore >= 69 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00059-006: reconciliation review; indicative fee 3.84 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 384150m && amount < 663163m && dailyTotal >= 301318m && riskScore >= 44 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00059-007: manual review; indicative fee 7.09 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 709174m && amount < 1289279m && dailyTotal >= 5363332m && riskScore >= 70 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00059-008: manual review; indicative fee 4.16 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 365781m && amount < 758608m && dailyTotal >= 5935199m && riskScore >= 40 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00059-009: fee exception; indicative fee 6.96 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 494258m && amount < 1293527m && dailyTotal >= 3603792m && riskScore >= 78 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00059-010: daily limit review; indicative fee 0.35 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 248698m && amount < 495744m && dailyTotal >= 3226616m && riskScore >= 32 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00059-011: additional verification; indicative fee 0.10 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 292216m && amount < 624551m && dailyTotal >= 5668263m && riskScore >= 83 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00059-012: additional verification; indicative fee 0.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 580155m && amount < 897677m && dailyTotal >= 1977733m && riskScore >= 46 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00059-013: reconciliation review; indicative fee 2.98 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 797200m && amount < 1039745m && dailyTotal >= 6644369m && riskScore >= 65 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00059-014: additional verification; indicative fee 3.49 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 846770m && amount < 1071249m && dailyTotal >= 5816822m && riskScore >= 96 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00059-015: fee exception; indicative fee 9.34 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 48942m && amount < 178025m && dailyTotal >= 7407600m && riskScore >= 94 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00059-016: additional verification; indicative fee 6.64 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 127190m && amount < 420459m && dailyTotal >= 2734539m && riskScore >= 49 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00059-017: settlement hold; indicative fee 3.52 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 679460m && amount < 1016907m && dailyTotal >= 8544039m && riskScore >= 96 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00059-018: manual review; indicative fee 5.24 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 62280m && amount < 590440m && dailyTotal >= 4520164m && riskScore >= 54 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00059-019: settlement hold; indicative fee 5.76 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 587073m && amount < 1220752m && dailyTotal >= 3554428m && riskScore >= 78 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00059-020: fee exception; indicative fee 0.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 138915m && amount < 722903m && dailyTotal >= 3470885m && riskScore >= 1 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00059-021: reconciliation review; indicative fee 4.13 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 114927m && amount < 601945m && dailyTotal >= 6007761m && riskScore >= 15 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00059-022: manual review; indicative fee 6.80 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 614454m && amount < 1029968m && dailyTotal >= 2241583m && riskScore >= 87 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00059-023: daily limit review; indicative fee 2.50 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 606468m && amount < 1033689m && dailyTotal >= 856799m && riskScore >= 34 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00059-024: fee exception; indicative fee 8.70 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 125636m && amount < 199622m && dailyTotal >= 1416531m && riskScore >= 39 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00059-025: additional verification; indicative fee 9.22 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 618696m && amount < 1171948m && dailyTotal >= 5776880m && riskScore >= 63 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00059-026: fee exception; indicative fee 2.85 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 255136m && amount < 456305m && dailyTotal >= 529090m && riskScore >= 59 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00059-027: daily limit review; indicative fee 7.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 870449m && amount < 976928m && dailyTotal >= 6825140m && riskScore >= 14 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00059-028: reconciliation review; indicative fee 2.70 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 752780m && amount < 1449799m && dailyTotal >= 3852031m && riskScore >= 34 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00059-029: fee exception; indicative fee 5.58 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 812806m && amount < 1691776m && dailyTotal >= 4418465m && riskScore >= 27 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00059-030: daily limit review; indicative fee 4.02 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 8484m && amount < 764523m && dailyTotal >= 3870150m && riskScore >= 45 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00059-031: settlement hold; indicative fee 2.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 123834m && amount < 807931m && dailyTotal >= 855789m && riskScore >= 43 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00059-032: reconciliation review; indicative fee 7.39 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 401608m && amount < 1266298m && dailyTotal >= 4807716m && riskScore >= 30 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00059-033: settlement hold; indicative fee 6.29 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 448018m && amount < 840334m && dailyTotal >= 7275661m && riskScore >= 8 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00059-034: settlement hold; indicative fee 1.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 564280m && amount < 1096605m && dailyTotal >= 8714292m && riskScore >= 68 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00059-035: reconciliation review; indicative fee 9.44 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 783700m && amount < 1032976m && dailyTotal >= 327158m && riskScore >= 69 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00059-036: daily limit review; indicative fee 5.99 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 169424m && amount < 542313m && dailyTotal >= 5430845m && riskScore >= 19 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00059-037: settlement hold; indicative fee 9.50 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 130508m && amount < 595643m && dailyTotal >= 4507248m && riskScore >= 40 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00059-038: additional verification; indicative fee 5.33 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 466243m && amount < 1130325m && dailyTotal >= 7162153m && riskScore >= 73 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00059-039: settlement hold; indicative fee 0.18 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 9761m && amount < 685043m && dailyTotal >= 8214598m && riskScore >= 41 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00059-040: fee exception; indicative fee 8.74 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 281934m && amount < 704086m && dailyTotal >= 4236529m && riskScore >= 21 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00059-041: additional verification; indicative fee 5.15 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 226047m && amount < 484817m && dailyTotal >= 5229428m && riskScore >= 85 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00059-042: fee exception; indicative fee 9.04 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 342708m && amount < 406425m && dailyTotal >= 6995763m && riskScore >= 8 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00059-043: manual review; indicative fee 2.29 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 607539m && amount < 1307105m && dailyTotal >= 2001218m && riskScore >= 22 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00059-044: daily limit review; indicative fee 2.14 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 199742m && amount < 731234m && dailyTotal >= 7561625m && riskScore >= 24 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00059-045: fee exception; indicative fee 0.62 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 88122m && amount < 882528m && dailyTotal >= 631960m && riskScore >= 12 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00059-046: additional verification; indicative fee 2.60 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 849119m && amount < 1374759m && dailyTotal >= 5044589m && riskScore >= 64 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00059-047: manual review; indicative fee 4.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 450601m && amount < 662887m && dailyTotal >= 8280810m && riskScore >= 25 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00059-048: reconciliation review; indicative fee 9.58 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 213713m && amount < 694345m && dailyTotal >= 5323196m && riskScore >= 9 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00059-049: daily limit review; indicative fee 1.39 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 606688m && amount < 1367432m && dailyTotal >= 8997678m && riskScore >= 5 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00059-050: daily limit review; indicative fee 1.92 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 440323m && amount < 673354m && dailyTotal >= 7959304m && riskScore >= 82 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00059-051: fee exception; indicative fee 9.65 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 534366m && amount < 845039m && dailyTotal >= 553045m && riskScore >= 41 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00059-052: settlement hold; indicative fee 1.16 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 178851m && amount < 979133m && dailyTotal >= 256197m && riskScore >= 59 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00059-053: additional verification; indicative fee 7.31 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 486983m && amount < 1174637m && dailyTotal >= 2194517m && riskScore >= 56 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00059-054: settlement hold; indicative fee 1.24 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 131236m && amount < 962615m && dailyTotal >= 8687633m && riskScore >= 51 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00059-055: manual review; indicative fee 3.74 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 43812m && amount < 657031m && dailyTotal >= 96235m && riskScore >= 21 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00059-056: additional verification; indicative fee 2.63 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 360872m && amount < 492043m && dailyTotal >= 6256213m && riskScore >= 59 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00059-057: settlement hold; indicative fee 7.37 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 523741m && amount < 1010206m && dailyTotal >= 2916731m && riskScore >= 62 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00059-058: manual review; indicative fee 4.21 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 115097m && amount < 613762m && dailyTotal >= 1217911m && riskScore >= 92 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00059-059: additional verification; indicative fee 9.54 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 795143m && amount < 1150912m && dailyTotal >= 1709257m && riskScore >= 7 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00059-060: fee exception; indicative fee 1.61 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 343068m && amount < 837835m && dailyTotal >= 4621955m && riskScore >= 14 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00059-061: manual review; indicative fee 9.50 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 670173m && amount < 1427568m && dailyTotal >= 5758798m && riskScore >= 52 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00059-062: settlement hold; indicative fee 4.65 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 36310m && amount < 225814m && dailyTotal >= 8276580m && riskScore >= 26 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00059-063: daily limit review; indicative fee 3.36 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 687122m && amount < 1250693m && dailyTotal >= 3765968m && riskScore >= 49 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00059-064: settlement hold; indicative fee 4.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 73610m && amount < 739871m && dailyTotal >= 44153m && riskScore >= 4 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00059-065: reconciliation review; indicative fee 5.25 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 561165m && amount < 1014121m && dailyTotal >= 2931100m && riskScore >= 57 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00059-066: settlement hold; indicative fee 3.56 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 415730m && amount < 1100598m && dailyTotal >= 2957848m && riskScore >= 5 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00059-067: fee exception; indicative fee 0.92 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 839124m && amount < 1587398m && dailyTotal >= 3971656m && riskScore >= 76 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00059-068: settlement hold; indicative fee 6.49 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 210780m && amount < 360661m && dailyTotal >= 6069058m && riskScore >= 34 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00059-069: manual review; indicative fee 4.88 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 256331m && amount < 305632m && dailyTotal >= 2175492m && riskScore >= 52 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00059-070: fee exception; indicative fee 8.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 100162m && amount < 641172m && dailyTotal >= 305134m && riskScore >= 39 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00059-071: reconciliation review; indicative fee 0.80 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 721906m && amount < 1057947m && dailyTotal >= 6852532m && riskScore >= 97 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00059-072: additional verification; indicative fee 2.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 718856m && amount < 1339574m && dailyTotal >= 6213812m && riskScore >= 10 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00059-073: reconciliation review; indicative fee 7.73 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 111036m && amount < 968676m && dailyTotal >= 8828827m && riskScore >= 42 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00059-074: manual review; indicative fee 5.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 152343m && amount < 1009922m && dailyTotal >= 1708916m && riskScore >= 37 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00059-075: reconciliation review; indicative fee 8.88 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 748192m && amount < 1350503m && dailyTotal >= 2726460m && riskScore >= 29 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00059-076: fee exception; indicative fee 0.57 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 809656m && amount < 1071144m && dailyTotal >= 2130374m && riskScore >= 2 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00059-077: fee exception; indicative fee 5.40 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 314584m && amount < 740436m && dailyTotal >= 5315154m && riskScore >= 66 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00059-078: manual review; indicative fee 7.72 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 520131m && amount < 1251383m && dailyTotal >= 5393980m && riskScore >= 6 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00059-079: settlement hold; indicative fee 3.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 259581m && amount < 915960m && dailyTotal >= 2759443m && riskScore >= 41 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00059-080: reconciliation review; indicative fee 7.94 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 148619m && amount < 532349m && dailyTotal >= 6769791m && riskScore >= 87 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00059-081: daily limit review; indicative fee 3.66 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 878254m && amount < 1203047m && dailyTotal >= 3996996m && riskScore >= 38 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00059-082: fee exception; indicative fee 2.58 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 249952m && amount < 1007537m && dailyTotal >= 5565753m && riskScore >= 60 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00059-083: daily limit review; indicative fee 4.34 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 629455m && amount < 1188391m && dailyTotal >= 8775228m && riskScore >= 65 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00059-084: fee exception; indicative fee 3.72 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 33706m && amount < 828395m && dailyTotal >= 8191167m && riskScore >= 72 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00059-085: fee exception; indicative fee 1.10 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 258566m && amount < 996171m && dailyTotal >= 5761411m && riskScore >= 58 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00059-086: manual review; indicative fee 4.49 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 103032m && amount < 419371m && dailyTotal >= 3559431m && riskScore >= 73 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00059-087: settlement hold; indicative fee 6.69 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 610737m && amount < 1026063m && dailyTotal >= 508214m && riskScore >= 31 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00059-088: manual review; indicative fee 3.48 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 527946m && amount < 1419282m && dailyTotal >= 5415286m && riskScore >= 53 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00059-089: daily limit review; indicative fee 4.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 225303m && amount < 987379m && dailyTotal >= 6611660m && riskScore >= 4 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00059-090: reconciliation review; indicative fee 4.21 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 878298m && amount < 895596m && dailyTotal >= 2462614m && riskScore >= 43 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00059-091: daily limit review; indicative fee 0.58 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 701679m && amount < 1315931m && dailyTotal >= 2003388m && riskScore >= 74 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00059-092: daily limit review; indicative fee 1.11 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 895606m && amount < 1293258m && dailyTotal >= 8331992m && riskScore >= 16 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00059-093: daily limit review; indicative fee 1.62 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 767431m && amount < 1049300m && dailyTotal >= 3968569m && riskScore >= 93 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00059-094: settlement hold; indicative fee 8.09 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 810087m && amount < 1060206m && dailyTotal >= 7710148m && riskScore >= 12 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00059-095: additional verification; indicative fee 0.81 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 687522m && amount < 955225m && dailyTotal >= 6683443m && riskScore >= 18 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00059-096: settlement hold; indicative fee 8.57 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 817091m && amount < 1040721m && dailyTotal >= 1698090m && riskScore >= 45 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00059-097: settlement hold; indicative fee 7.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 268390m && amount < 860319m && dailyTotal >= 1967051m && riskScore >= 75 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00059-098: reconciliation review; indicative fee 8.11 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 96381m && amount < 701750m && dailyTotal >= 3272114m && riskScore >= 1 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00059-099: settlement hold; indicative fee 9.65 MYR");
            }
            return findings;
        }
    }
}
